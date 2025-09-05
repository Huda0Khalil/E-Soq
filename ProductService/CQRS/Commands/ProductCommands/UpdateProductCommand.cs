using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Extensions;
using ProductService.Services.Repository;
using System.Linq;

namespace ProductService.CQRS.Commands.ProductCommands
{
    public class UpdateProductCommand:IRequest<Product>
    {
        public Guid Id { get; set; } 
        public ProductDto ProductDto { get; set; }   
    }
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Product>
    {
        private readonly IRepository<Product> _repository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IWebHostEnvironment _env;
        public UpdateProductCommandHandler(IRepository<Product> repository, IRepository<Image> imageRepository, IWebHostEnvironment env)
        {
            _repository = repository;
            _imageRepository = imageRepository;
            _env = env;
        }
        public async Task<Product> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync<Product>(request.Id, include: q => q.Include(i => i.Images));
            var updatedProduct = request.ProductDto.ToUpdateEntity(product);
            _repository.Update(updatedProduct);
            var oldImages = await _imageRepository.GetAllAsync<Image>();
            oldImages = oldImages.Where(i => i.ProductId == request.Id).ToList();
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);
            if (oldImages != null && oldImages.Count > 0 && request.ProductDto.NewImages != null)
            {
                // Fix: Compare ImageUrl strings with OldImagesUrls instead of NewImages (which contains IFormFile)
                var imagesToDelete = oldImages
                    .Where(img => !request.ProductDto.OldImagesUrls.Contains(img.ImageUrl)).ToList();

                foreach (var image in imagesToDelete)
                {
                    // Delete from disk
                    var filePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    await _imageRepository.DeleteAsync<Image>(image.Id);
                }
            }

            if (request.ProductDto.NewImages != null && request.ProductDto.NewImages.Count > 0)
            {
                foreach (var image in request.ProductDto.NewImages)
                {
                    var fileName = $"{Guid.NewGuid()}_{image.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await image.CopyToAsync(stream);

                    var imageEntity = new Image
                    {
                        ImageUrl = $"/uploads/{fileName}",
                        ProductId = product.Id,
                    };

                    await _imageRepository.AddAsync(imageEntity);
                }
            }

            return updatedProduct;

        }

        // Helper method to save IFormFile and return its URL
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var filePath = Path.Combine("wwwroot/images", file.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return $"/images/{file.FileName}";
        }
    }

}
