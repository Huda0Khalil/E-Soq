
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OrderService.Data;
using OrderService.Data.SettingsData;
using RabbitMQ.Client;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OrderService.Services.BackgroundServices
{
    public class OutboxPublisherService : BackgroundService
    {
        private readonly ILogger<OutboxPublisherService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly RabbitMqSettings _rabbitMqSettings;


        public OutboxPublisherService(ILogger<OutboxPublisherService> logger, IServiceProvider serviceProvider, IOptions<RabbitMqSettings> options)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _rabbitMqSettings = options.Value;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OutboxPublisherService is starting...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    // Get unpublished messages
                    var messages = await context.OutboxMessages
                        .Where(m => !m.Published)
                        .Take(10)
                        .ToListAsync(stoppingToken);
                    if (messages.Any())
                    {
                        var factory = new ConnectionFactory
                        {
                            HostName = _rabbitMqSettings.Host,
                            Port = _rabbitMqSettings.Port,
                            UserName = _rabbitMqSettings.UserName,
                            Password = _rabbitMqSettings.Password
                        };
                        using var connection = factory.CreateConnection();
                        using var channel = connection.CreateModel();

                        channel.QueueDeclare(
                            queue: _rabbitMqSettings.Queues["product-stock"],
                            durable: true,
                            exclusive: false,
                            autoDelete: false,
                            arguments: null
                        );
                        foreach (var message in messages)
                        {
                            var body = Encoding.UTF8.GetBytes(message.Payload);

                            channel.BasicPublish(
                                exchange: "",
                                routingKey: _rabbitMqSettings.Queues["product-stock"],
                                basicProperties: null,
                                body: body
                            );
                            // Mark as published
                            message.Published = true;
                            _logger.LogInformation($"Published message {message.Id}");
                        }

                        await context.SaveChangesAsync(stoppingToken);
                    }
                    await Task.Delay(5000, stoppingToken); // Wait before checking again
                }
                catch (Exception ex)
                {
                    {
                        _logger.LogError(ex, "Error occurred while publishing outbox messages.");
                        await Task.Delay(5000, stoppingToken);
                    }
                }
                _logger.LogInformation("OutboxPublisherService is stopping...");
            }
        }
    }
}
