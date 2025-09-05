using System.Text.Json.Serialization;

namespace ProductService.Data.Entities
{
    public class Category
    {
        public int Id { get; set; } 
        public required string Name { get; set; }            
        public required string Description { get; set; }
        [JsonIgnore]
        public Image Image { get; set; } 
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
