namespace OrderService.Data.SettingsData
{
    public class StockUpdateResultMessage
    {
        public Guid OrderId { get; set; }
        public bool Success { get; set; }
        public string FailureReason { get; set; } 
    }
}
