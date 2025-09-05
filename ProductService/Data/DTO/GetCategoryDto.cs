using ProductService.Data.Entities;
using System.Text.Json.Serialization;

namespace ProductService.Data.DTO
{
    public class GetCategoryDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public Image Image { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
