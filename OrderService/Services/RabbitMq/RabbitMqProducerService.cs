using Microsoft.Extensions.Options;
using OrderService.Data.SettingsData;
using RabbitMQ.Client;
using System.Text;

namespace OrderService.Services.RabbitMq
{
    public class RabbitMqProducerService
    {
        private readonly RabbitMqSettings _settings;
        public RabbitMqProducerService(IOptions<RabbitMqSettings> rabbitMqSettings)
        {
            _settings = rabbitMqSettings.Value;
        }
        public async Task PublishMessageAsync<T>(string message)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _settings.Host,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            {
                channel.QueueDeclare(queue: _settings.Queues["product-stock"], durable: true, exclusive: false, autoDelete: false, arguments: null);
                var body = Encoding.UTF8.GetBytes(message);

                // Fix: Use the correct overload of BasicPublishAsync with all required parameters
                channel.BasicPublish(
                   exchange: "",
                   routingKey: _settings.Queues["product-stock"],
                   mandatory: false,
                   basicProperties: null,
                   body: body
               );
            }
        }
    }
    }
