using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Data.Entities;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Query.ProductQuery
{
    public class GetProductsByIdsQuery:IRequest<List<Product>>
    {
        public List<Guid> Ids { get; set; }
    }
    public class GetProductsByIdsQueryHandler : IRequestHandler<GetProductsByIdsQuery, List<Product>>
    {
        private readonly IRepository<Product> _repository;
        public GetProductsByIdsQueryHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> Handle(GetProductsByIdsQuery request, CancellationToken cancellationToken)
        {
            var AllProucts = await _repository.GetAllAsync<Product>(include: query => query.Include(x => x.Images).Include(x => x.Category));
            return AllProucts.Where(p => request.Ids.Contains(p.Id)).ToList();
        }
    }


}
