using ProductService.Data.Entities;

namespace ProductService.Data.Model
{
    public class CategoryModel
    {
        public int Id { get; set; }
        public  string Name { get; set; }
        public  string Description { get; set; }
        public Image Image { get; set; } = null!;
    }
}
