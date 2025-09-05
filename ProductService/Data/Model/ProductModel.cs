using ProductService.Data.Entities;
using Swashbuckle.AspNetCore.Annotations;
//using Swashbuckle.AspNetCore.Annotations;

namespace ProductService.Data.Model
{
    public class ProductModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }

        [SwaggerSchema("Select multiple images")] // This attribute requires the correct namespace
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
