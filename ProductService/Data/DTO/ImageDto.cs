namespace ProductService.Data.DTO
{
    public class ImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int? CategoryId { get; set; }
        public int? ProductId { get; set; }
    }
}
