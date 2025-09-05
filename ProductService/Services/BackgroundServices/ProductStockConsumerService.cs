
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProductService.Data;
using ProductService.Data.DTO;
using ProductService.Data.SettingsData;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace ProductService.Services.BackgroundServices
{
    public class ProductStockConsumerService : BackgroundService
    {

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProductStockConsumerService> _logger;
        private readonly RabbitMqSettings _rabbitMqSettings;
        private readonly IStockResultPublisherService _publisher;
        
        public ProductStockConsumerService(IServiceScopeFactory scopeFactory, ILogger<ProductStockConsumerService> logger, IOptions<RabbitMqSettings> rabbitMqSettings, IStockResultPublisherService publisher)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _rabbitMqSettings = rabbitMqSettings.Value;
            _publisher = publisher;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _rabbitMqSettings.Host,
                Port = _rabbitMqSettings.Port,
                UserName = _rabbitMqSettings.UserName,
                Password = _rabbitMqSettings.Password
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: _rabbitMqSettings.Queues["product-stock"],
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                _logger.LogInformation("Received message: " + message);

                try
                {
                    var root = JsonConvert.DeserializeObject<UpdateStockRoot>(message);
                    var items = root?.Order?.Items;

                    if (items == null || !items.Any())
                    {
                        _logger.LogWarning("No items found in the received message.");
                        channel.BasicAck(ea.DeliveryTag, false);
                        return;
                    }

                    var failureReasons = "";
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    using var transaction = await dbContext.Database.BeginTransactionAsync();

                    try
                    {
                        foreach (var item in items)
                        {
                            var product = await dbContext.Products.FindAsync(item.ProductId);
                            if (product == null)
                            {
                                failureReasons = $"Product not found: {item.ProductId}";
                                continue;
                            }

                            if (root.IsRevert)
                            {
                                product.Stock += item.Quantity;
                            }
                            else
                            {
                                if (product.Stock >= item.Quantity)
                                {
                                    product.Stock -= item.Quantity;
                                }
                                else
                                {
                                    failureReasons= $"Insufficient stock for Product ID: {product.Id}. Available: {product.Stock}, Requested: {item.Quantity}";
                                    _logger.LogWarning($"Stock check failed for Product ID: {product.Id}");
                                    await transaction.RollbackAsync();

                                    // Send failure message
                                    try
                                    {
                                         _publisher.PublishStockResult(new StockUpdateResultMessage
                                        {
                                            OrderId = root.Order.Id,
                                            Success = false,
                                            FailureReason = failureReasons
                                        });
                                        channel.BasicAck(ea.DeliveryTag, false);
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError(ex, "Failed to publish stock result message.");
                                    }

                                    // Do not acknowledge – force retry or move to dead-letter
                                    return;
                                }
                            }
                        }

                        await dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        // All succeeded
                        if(!root.IsRevert)
                        {
                            _publisher.PublishStockResult(new StockUpdateResultMessage
                            {
                                OrderId = root.Order.Id,
                                Success = true
                            });
                        }
                                             

                        channel.BasicAck(ea.DeliveryTag, false);
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        _logger.LogError(ex, "Transaction error during stock update");

                        _publisher.PublishStockResult(new StockUpdateResultMessage
                        {
                            OrderId = root.Order.Id,
                            Success = false,
                            FailureReason = "Transaction failed: " + ex.Message
                        });

                        // Let message retry
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing stock update message.");
                    // Do NOT ack, let it go to retry or dead-letter
                }
            };

            channel.BasicConsume(
                queue: _rabbitMqSettings.Queues["product-stock"],
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
        }

        //protected override Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    var factory = new ConnectionFactory
        //    {
        //        HostName = _rabbitMqSettings.Host,
        //        Port = _rabbitMqSettings.Port,
        //        UserName = _rabbitMqSettings.UserName,
        //        Password = _rabbitMqSettings.Password
        //    };

        //    var connection = factory.CreateConnection();
        //    var channel = connection.CreateModel();

        //    channel.QueueDeclare(
        //        queue: _rabbitMqSettings.QueueName,
        //        durable: true,
        //        exclusive: false,
        //        autoDelete: false,
        //        arguments: null
        //    );

        //    var consumer = new EventingBasicConsumer(channel);
        //    consumer.Received += async (model, ea) =>
        //    {
        //        var body = ea.Body.ToArray();
        //        var message = Encoding.UTF8.GetString(body);

        //        try
        //        {
        //            var root = JsonConvert.DeserializeObject<UpdateStockRoot>(message);
        //            var updateMessages = root.Items.Select(item => new UpdateProductStockMessage
        //            {
        //                ProductId = item.ProductId,
        //                Quantity = item.Quantity,
        //                IsRevert = root.IsRevert
        //            }).ToList();

        //            if (updateMessages.Count > 0)
        //            {
        //                using var scope = _scopeFactory.CreateScope();
        //                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        //                foreach (var updateMessage in updateMessages)
        //                {
        //                    var product = await dbContext.Products.FindAsync(updateMessage.ProductId);
        //                    if (product != null)
        //                    {
        //                        if (updateMessage.IsRevert)
        //                            product.Stock += updateMessage.Quantity;
        //                        else
        //                            product.Stock -= updateMessage.Quantity;

        //                        await dbContext.SaveChangesAsync();
        //                        _logger.LogInformation($"Stock updated for Product ID: {product.Id}");
        //                    }
        //                }
        //            }

        //            channel.BasicAck(ea.DeliveryTag, false);
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, "Error processing stock update message.");
        //        }
        //    };

        //    channel.BasicConsume(queue: _rabbitMqSettings.QueueName, autoAck: false, consumer: consumer);

        //    // Keep service alive
        //    return Task.Delay(Timeout.Infinite, stoppingToken);
        //}

        //protected override Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    var factory = new ConnectionFactory
        //    {
        //        HostName = _rabbitMqSettings.Host,
        //        Port = _rabbitMqSettings.Port,
        //        UserName = _rabbitMqSettings.UserName,
        //        Password = _rabbitMqSettings.Password
        //    };
        //    var connection = factory.CreateConnection();
        //    var channel = connection.CreateModel();

        //    channel.QueueDeclare(
        //        queue: _rabbitMqSettings.QueueName,
        //        durable: true,
        //        exclusive: false,
        //        autoDelete: false,
        //        arguments: null
        //    );
        //    var consumer = new EventingBasicConsumer(channel);
        //    try
        //    {
        //        consumer.Received += async (model, ea) =>
        //        {
        //            var body = ea.Body.ToArray();
        //            var message = Encoding.UTF8.GetString(body);
        //            _logger.LogInformation("Received message: " + message);

        //            try
        //            {
        //                var root = JsonConvert.DeserializeObject<UpdateStockRoot>(message);

        //                var items = root?.Order?.Items;

        //                if (items == null || !items.Any())
        //                {
        //                    _logger.LogWarning("No items found in the received message.");
        //                    channel.BasicAck(ea.DeliveryTag, false);
        //                    return;
        //                }
        //                var ResultMessage = new List<StockUpdateResultMessage>();
        //                List<Guid> productIds = new List<Guid>();
        //                List<string> failureReasons = new List<string>();

        //                using var scope = _scopeFactory.CreateScope();
        //                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        //                using var transaction = await dbContext.Database.BeginTransactionAsync();
        //                try
        //                {
        //                    foreach (var item in items)
        //                    {
        //                        var productId = item.ProductId;
        //                        var quantity = item.Quantity;

        //                        var product = await dbContext.Products.FindAsync(productId);
        //                        if (product != null)
        //                        {
        //                            if (root.IsRevert)
        //                                product.Stock += quantity;
        //                            else
        //                            {
        //                                if (product.Stock >= quantity)
        //                                    product.Stock -= quantity;
        //                                else
        //                                {
        //                                    productIds.Add(productId);
        //                                    failureReasons.Add($"Insufficient stock for Product ID: {product.Id}. Current stock: {product.Stock}, Requested: {quantity}");
        //                                    _logger.LogWarning($"Insufficient stock for Product ID: {product.Id}. Current stock: {product.Stock}, Requested: {quantity}");
        //                                    await transaction.RollbackAsync();
        //                                    break;
        //                                }
        //                            }

        //                            _logger.LogInformation($"Stock updated for Product ID: {product.Id}");
        //                        }
        //                        else
        //                        {
        //                            _logger.LogWarning($"Product not found for ID: {productId}");
        //                        }
        //                    }
        //                    await dbContext.SaveChangesAsync();

        //                    await transaction.CommitAsync();
        //                }
        //                catch (Exception ex)
        //                {
        //                    _logger.LogError(ex, "Error updating stock in database.");
        //                    await transaction.RollbackAsync();
        //                    _publisher.PublishStockResult(new StockUpdateResultMessage
        //                    {
        //                        OrderId = root.Order.Id,
        //                        Success = false,
        //                        FailureReason = new List<string> { "Database error during stock update." }
        //                    });
        //                    throw; // Re-throw to prevent RabbitMQ ack
        //                }

        //                if (productIds.Count > 0)
        //                {
        //                    _publisher.PublishStockResult(new StockUpdateResultMessage
        //                    {
        //                        OrderId = root.Order.Id,
        //                        Success = false,
        //                        FailureReason = failureReasons
        //                    });
        //                }
        //                else
        //                {
        //                    _publisher.PublishStockResult(new StockUpdateResultMessage
        //                    {
        //                        OrderId = root.Order.Id,
        //                        Success = true
        //                    });
        //                }
        //                channel.BasicAck(ea.DeliveryTag, false);
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.LogError(ex, "Error processing stock update message.");
        //            }
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error setting up RabbitMQ consumer.");
        //    }

        //    channel.BasicConsume(
        //        queue: _rabbitMqSettings.QueueName,
        //        autoAck: false,
        //        consumer: consumer
        //    );
        //    return Task.CompletedTask;
        //}
    }
}

/*
  try
            {
                var root = JsonConvert.DeserializeObject<UpdateStockRoot>(message);
                List<UpdateProductStockMessage> updateMessages = root.Items
                    .Select(item => new UpdateProductStockMessage
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        IsRevert = root.IsRevert
                    }).ToList();
                if (updateMessages.Count > 0)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    foreach (var updateMessage in updateMessages)
                    {
                            var product = await dbContext.Products.FindAsync(updateMessage.ProductId);
                            if (product != null)
                            {
                                if (updateMessage.IsRevert)
                                    product.Stock += updateMessage.Quantity;
                                else
                                    product.Stock -= updateMessage.Quantity;

                                await dbContext.SaveChangesAsync();
                                _logger.LogInformation($"Stock updated for Product ID: {product.Id}");
                            }
                            // Assuming you have a Product entity with a Stock property
                            // and a method to update the stock based on the message
                            // You may need to adjust this part based on your actual data model

                        }
                    }

                    channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing stock update message.");
                    // Optionally: channel.BasicNack or send to dead-letter queue
                }
 */
