using MediatR;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Extensions;
using ProductService.Services.Repository;
//using static System.Net.Mime.MediaTypeNames;

namespace ProductService.CQRS.Commands.CategoryCommands
{
    public class UpdateCategoryCommand:IRequest<Category>
    {
        public int Id { get; set; }
        public required CreateCategoryDto Category { get; set; }
    }
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Category>
    {
        private readonly IRepository<Category> _repositoryCategory;
        private readonly IRepository<Image> _imageRepository;
        private readonly IWebHostEnvironment _env;

        public UpdateCategoryCommandHandler(IRepository<Category> repositoryCategory, IRepository<Image> imageRepository, IWebHostEnvironment env)
        {
            _repositoryCategory = repositoryCategory;
            _imageRepository = imageRepository;
            _env = env;
        }
        public async Task<Category> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _repositoryCategory.GetByIdAsync<Category>(request.Id);
            if (category == null)
                throw new Exception("Category not found.");

            // Update category fields
            var updatedCategory = request.Category.UpdateEntity(category);
            if (request.Category.file != null) 
            { 
               var previousImage = await _imageRepository.FirstOrDefaultAsync<Image>(img => img.CategoryId == updatedCategory.Id);
                if (previousImage != null) 
                {
                    // Delete from disk
                    var filePathprevious = Path.Combine("wwwroot", previousImage.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (File.Exists(filePathprevious))
                    {
                        File.Delete(filePathprevious);
                    }
                    await _imageRepository.DeleteAsync<Image>(previousImage.Id); // Specify the type argument explicitly

                }
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var uniqeFileName = $"{Guid.NewGuid()}_{request.Category.file.FileName}";
                var filePath = Path.Combine(uploadsFolder, uniqeFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await request.Category.file.CopyToAsync(stream);
                }
                var newImage = new Image
                {
                    ImageUrl = $"/uploads/{uniqeFileName}",
                    CategoryId = updatedCategory.Id
                };
                await _imageRepository.AddAsync(newImage);
            }
            _repositoryCategory.Update<Category>(updatedCategory);          

            return updatedCategory;
        }
    }

}
