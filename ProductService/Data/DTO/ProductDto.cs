using ProductService.Data.Entities;

namespace ProductService.Data.DTO
{
    public class ProductDto
    {
        public Guid Id { get; set; } = new Guid();
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
       // public Category Category { get; set; }
        public int CategoryId { get; set; }

        //public List<Image> Images { get; set; } = new List<Image>();
        public List<IFormFile>? NewImages { get; set; }

        public List<String> OldImagesUrls { get; set; } = new List<string>();
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
