
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrderService.Data;
using OrderService.Data.Entities;
using OrderService.Data.SettingsData;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace OrderService.Services.BackgroundServices
{
    public class StockResponseConsumer : BackgroundService
    {
        private readonly ILogger<StockResponseConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly RabbitMqSettings _rabbitMqSettings;

        public StockResponseConsumer(
            ILogger<StockResponseConsumer> logger,
            IServiceScopeFactory scopeFactory,
            IOptions<RabbitMqSettings> options)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _rabbitMqSettings = options.Value;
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
                queue: _rabbitMqSettings.Queues["stock-result-queue"], 
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var result = JsonConvert.DeserializeObject<StockUpdateResultMessage>(message);
                    _logger.LogInformation("Stock update result received for OrderId: {OrderId}", result.OrderId);

                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var order = await dbContext.Orders.FindAsync(result.OrderId);
                    if (order != null)
                    {
                        if (result.Success)
                        {
                            order.Status = OrderStatus.Confirmed;
                        }
                        else
                        {
                            order.Status = OrderStatus.Rejected;
                        }

                        await dbContext.SaveChangesAsync();
                    }

                    channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process stock response message.");
                }
            };

            channel.BasicConsume(
                queue: _rabbitMqSettings.Queues["stock-result-queue"],
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
                   
        }
    }
}
