using System.Text.Json.Serialization;

namespace ProductService.Data.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = new Guid();  
        public string Name { get; set; }            
        public string Description { get; set; }     
        public decimal Price { get; set; }          
        public int Stock { get; set; }              
        public Category Category { get; set; }        
        public int CategoryId { get; set; }
        public List<Image> Images { get; set; } = new List<Image>();
        //public string ImageUrl { get; set; }       
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
