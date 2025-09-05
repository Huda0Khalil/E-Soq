using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;

namespace ProductService.Extensions
{
    public static class CategoryExtension
    {
        public static Category ToEntity(this CategoryModel model)
        {
            if (model == null) return null;
            return new Category
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description
            };
        }
        public static Category ToEntity(this CreateCategoryDto dto)
        {
            if (dto == null) return null;
            return new Category
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
        }
        public static GetCategoryDto ToGetDto(this Category entity)
        {
            if (entity == null) return null;
            return new GetCategoryDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Image = entity.Image,
                Products = entity.Products
            };
        }
        public static List<GetCategoryDto> ToGetListDto(this List<Category> entities)
        {
            if (entities == null || !entities.Any()) return null;
            return entities.Select(e => e.ToGetDto()).ToList();
        }
        public static Category UpdateEntity(this CreateCategoryDto dto, Category entity)
        {
            if (dto == null || entity == null) return null;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            return entity;
        }
    }
}
