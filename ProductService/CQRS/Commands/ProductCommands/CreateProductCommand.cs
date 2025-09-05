using MediatR;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Extensions;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Commands.ProductCommands
{
    public class CreateProductCommand : IRequest<Guid>
    {
        public ProductModel Product { get; set; }
    }
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IRepository<Product> _repository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IWebHostEnvironment _env;

        public CreateProductCommandHandler(IRepository<Product> repository, IRepository<Image> imageRepository, IWebHostEnvironment env)
        {
            _repository = repository;
            _imageRepository = imageRepository;
            _env = env;
        }
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            Product productEntity = request.Product.ToEntity();
            var product = await _repository.AddAsync<Product>(productEntity);
            if (request.Product.Images != null && request.Product.Images.Count > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);
                foreach (var file in request.Product.Images)
                {
                    var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var image = new Image
                    {
                        ImageUrl = $"/uploads/{uniqueFileName}",
                        ProductId = product.Id,
                      //  CategoryId = request.Product.CategoryId
                    };

                    await _imageRepository.AddAsync(image);
                }                
            }        
            return product.Id;
        }
    }
}
