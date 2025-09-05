using ProductService.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace ProductService.Data.DTO
{
    public class CreateCategoryDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public required string Name { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [MinLength(8, ErrorMessage = "Description must be at lest 8 charachter.")]
        [MaxLength(100, ErrorMessage = "Description cannot have more than 100 charachter.")]

        public required string Description { get; set; } = null!;

        [Required(ErrorMessage = "Image is required.")]
        public required IFormFile file { get; set; }

        //        {a
        //  "id": 0,
        //  "name": "test image",
        //  "description": "test test test",
        //  "image": {
        //    "imageUrl": "test"   

        //  }
        //}
    }
}
