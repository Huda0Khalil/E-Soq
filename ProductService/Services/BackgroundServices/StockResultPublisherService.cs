using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProductService.Data.DTO;
using ProductService.Data.SettingsData;
using RabbitMQ.Client;
using System.Text;

namespace ProductService.Services.BackgroundServices
{
    public class StockResultPublisherService: IStockResultPublisherService
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly RabbitMqSettings _rabbitMqSettings;

        public StockResultPublisherService(IOptions<RabbitMqSettings> rabbitMqSettings)
        {
            _rabbitMqSettings = rabbitMqSettings.Value;
            var factory = new ConnectionFactory
            {
                HostName = _rabbitMqSettings.Host,
                Port = _rabbitMqSettings.Port,
                UserName = _rabbitMqSettings.UserName,
                Password = _rabbitMqSettings.Password
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.QueueDeclare(queue: _rabbitMqSettings.Queues["stock-result-queue"], durable: false, exclusive: false, autoDelete: false);
        }

        public void PublishStockResult(StockUpdateResultMessage message)
        {
            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));
            _channel.BasicPublish(exchange: "", routingKey: _rabbitMqSettings.Queues["stock-result-queue"], body: body);
        }
    }
}
