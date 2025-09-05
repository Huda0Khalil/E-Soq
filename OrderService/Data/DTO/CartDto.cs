namespace OrderService.Data.DTO
{
    public class CartDto
    {
        public Guid UserId { get; set; }
        public List<CartItem> Items { get; set; } 
    }
    public class CartItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
