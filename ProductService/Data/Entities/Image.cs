namespace ProductService.Data.Entities
{
    public class Image
    {
        public int Id { get; set; }
        public required string ImageUrl { get; set; }
        public Category? Category { get; set; } = null!;
        public int? CategoryId { get; set; }
        public Product? Product { get; set; } = null!;
        public Guid? ProductId { get; set; }
    }
}
