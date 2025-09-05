using MediatR;
using ProductService.Data.Entities;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Commands.ProductCommands
{
    public class DeleteProductCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IRepository<Product> _repository;
        private readonly IRepository<Image> _imageRepository;

        public DeleteProductCommandHandler(IRepository<Product> repository, IRepository<Image> imageRepository)
        {
            _repository = repository;
            _imageRepository = imageRepository;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync<Product>(request.Id);
            if (product != null)
            {
                // Delete associated images

                var images = await _imageRepository.GetAllAsync<Image>();
                images = images.Where(i => i.ProductId == product.Id).ToList();
                if (images != null && images.Count > 0)
                {
                    foreach (var image in images)
                    {
                        // Delete from disk
                        var filePath = Path.Combine("wwwroot", image.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                        await _imageRepository.DeleteAsync<Image>(image.Id); // Specify the type argument explicitly
                    }
                }
                await _repository.DeleteAsync<Product>(product.Id); // Specify the type argument explicitly
                return true;
            }
            return false;
        }
    }
}








