using System.Text.Json.Serialization;

namespace OrderService.Data.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }

        public Guid OrderId { get; set; }

        [JsonIgnore]
        public Order? Order { get; set; }

        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

}
