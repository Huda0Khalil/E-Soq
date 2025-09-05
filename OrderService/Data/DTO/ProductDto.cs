namespace OrderService.Data.DTO
{
    public class ProductDto
    {
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }
}
