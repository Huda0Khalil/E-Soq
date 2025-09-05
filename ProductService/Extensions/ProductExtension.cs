using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;

namespace ProductService.Extensions
{
    public static class ProductExtension
    {
        public static Product ToEntity(this ProductModel model)
        {
            if (model == null) return null;

            return new Product
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Stock = model.Stock,
                CategoryId = model.CategoryId,
                AddedAt = model.AddedAt
            };
        }
        public static Product ToEntity(this ProductDto dto)
        {
            if (dto == null) return null;

            return new Product
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                //Images = dto.ImageUrls?.Select(url => new Image { ImageUrl = url }).ToList(),
                AddedAt = dto.AddedAt
            };
        }
        public static Product ToUpdateEntity(this ProductDto model, Product entity)
        {
            if (model == null || entity == null) return null;

            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.Price = model.Price;
            entity.Stock = model.Stock;
            entity.CategoryId = model.CategoryId;
            //entity.ImageUrl = model.ImageUrl;
            entity.AddedAt = model.AddedAt;
            return entity;
        }
        public static ProductModel ToModel(this ProductDto dto)
        {
            if (dto == null) return null;
            return new ProductModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
                //Images = dto.ImageUrls?.Select(url => new Image { ImageUrl = url }).ToList(),
                AddedAt = dto.AddedAt
            };
        }
        public static ProductModel ToModel(this Product entity)
        {
            if (entity == null) return null;
            return new ProductModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price,
                Stock = entity.Stock,
                CategoryId = entity.CategoryId,
                //Images = entity.ImageUrls?.Select(url => new Image { ImageUrl = url }).ToList(),
                AddedAt = entity.AddedAt
            };
        }
    }
}
