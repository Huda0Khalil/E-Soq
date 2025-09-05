using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Data.Entities;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Query.ProductQuery
{
    public class GetProductByIdQuery : IRequest<Product>
    {
        public Guid Id { get; set; }
    }
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product>
    {
        private readonly IRepository<Product> _repository;
        public GetProductByIdQueryHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }
        public async Task<Product> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync<Product>(request.Id,include: q=> q.Include(x => x.Images).Include(x => x.Category));
            return product;
        }

    }
}
