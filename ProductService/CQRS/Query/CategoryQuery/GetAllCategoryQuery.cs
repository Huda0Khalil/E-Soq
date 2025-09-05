using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Extensions;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Query.CategoryQuery
{
    public class GetAllCategoryQuery : IRequest<List<GetCategoryDto>> { }
    public class GetAllCategoryQueryHandler : IRequestHandler<GetAllCategoryQuery, List<GetCategoryDto>>
    {
        private readonly IRepository<Category> _repository;
        public GetAllCategoryQueryHandler(IRepository<Category> repository)
        {
            _repository = repository;
        }
        public async Task<List<GetCategoryDto>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            var categories = await _repository.GetAllAsync<Category>(
                include: query => query.Include(c => c.Image).Include(c => c.Products)
            );
            if(categories != null || categories.Any())
            {
                return categories.ToGetListDto();
            }
            return null;
        }

    }
}
