namespace OrderService.Data.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? UserName { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; } // e.g., Pending, Confirmed, Cancelled

        public string paymentMethod { get; set; } = "cache";// e.g., Cash, CreditCard, etc.
        public string RecipientName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public ICollection<OrderItem> Items { get; set; }
    }
    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2,
        Rejected = 3,
    }
}
