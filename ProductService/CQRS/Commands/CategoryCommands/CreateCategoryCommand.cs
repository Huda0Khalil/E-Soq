using MediatR;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Extensions;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Commands.CategoryCommands
{
    public class CreateCategoryCommand : IRequest<Category>
    {
        public required CreateCategoryDto categoryDto { get; set; }
    }
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Category>
    {
        private readonly IRepository<Category> _repositoryCategory;
        private readonly IRepository<Image> _repositoryImage;
        private readonly IWebHostEnvironment _env;
        public CreateCategoryCommandHandler(IRepository<Category> repositoryCategory, IRepository<Image> repositoryImage, IWebHostEnvironment env)
        {
            _repositoryCategory = repositoryCategory;
            _repositoryImage = repositoryImage;
            _env = env;
        }
        public async Task<Category> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryEntity = request.categoryDto.ToEntity();
            var category = await _repositoryCategory.AddAsync<Category>(categoryEntity);
            if (category == null)
            {
                throw new Exception("Category could not be created.");
            }
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);
            var uniqeFileName = $"{Guid.NewGuid()}_{request.categoryDto.file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqeFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.categoryDto.file.CopyToAsync(stream);
            }

            var Image = new Image
            {
                //Id = category.Id,
                ImageUrl = $"/uploads/{uniqeFileName}",
                CategoryId = category.Id
            };
            var image = await _repositoryImage.AddAsync<Image>(Image);
            return category;
        }
    }

}
