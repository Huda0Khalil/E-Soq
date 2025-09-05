namespace ProductService.Data.SettingsData
{
    public class RabbitMqSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public Dictionary<string, string> Queues { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
