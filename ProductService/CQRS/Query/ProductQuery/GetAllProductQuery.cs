using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductService.Data.Entities;
using ProductService.Data.Model;
using ProductService.Extensions;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Query.ProductQuery
{
    public record GetAllProductQuery : IRequest<List<Product>>
    {
       // public List<Product> Products { get; set; }
    }
    public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, List<Product>>
    {
        private readonly IRepository<Product> _repository;
        public GetAllProductQueryHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync<Product>(include: query => query.Include(x => x.Images).Include(x => x.Category));
            //var productsModel = products.ForEach(product =>
            //{
            //    product.ToModel();

            //    }) ;

            return products;
        }

    }
}
