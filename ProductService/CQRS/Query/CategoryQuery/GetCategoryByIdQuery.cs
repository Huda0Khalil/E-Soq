using MediatR;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Services.Repository;
using ProductService.Extensions;
using Microsoft.EntityFrameworkCore;

namespace ProductService.CQRS.Query.CategoryQuery
{
    public class GetCategoryByIdQuery:IRequest<GetCategoryDto>
    {
        public int Id { get; set; }
    }
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryDto>
    {
        private readonly IRepository<Category> _repository;
        public GetCategoryByIdQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<GetCategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _repository.GetByIdAsync<Category>(
                request.Id,
                include: query => query.Include(c => c.Image).Include(c => c.Products).ThenInclude(p => p.Images)
            );
            if (category != null)
            {
                return category.ToGetDto();
            }
            
                return null;
        }
    }

}
