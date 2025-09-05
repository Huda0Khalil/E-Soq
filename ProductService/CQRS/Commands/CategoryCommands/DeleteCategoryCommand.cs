using MediatR;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Commands.CategoryCommands
{
    public class DeleteCategoryCommand:IRequest<bool>
    {
        public int Id { get; set; }
    }
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly IRepository<Category> _repository;
        public DeleteCategoryCommandHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync<Category>(request.Id);
            if (category != null)
            {
                await _repository.DeleteAsync<Category>(category.Id); 
                return true;
            }
            return false;
        }
    }
}
