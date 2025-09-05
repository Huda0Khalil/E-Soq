namespace CartService.Data
{
    public class Cart
    {
        public Guid UserId { get; set; }
        public List<CartItem> Items { get; set; } = new();

    }
    public class CartItem
    {
        public Guid ProductId { get; set; }
        //public string ProductName { get; set; }
        //public decimal Price { get; set; }
        public int Quantity { get; set; }
        //public string ImageUrl { get; set; }
    }
}
