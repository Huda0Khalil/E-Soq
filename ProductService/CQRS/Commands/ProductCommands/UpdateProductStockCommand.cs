using MediatR;
using ProductService.Data.DTO;
using ProductService.Data.Entities;
using ProductService.Services.Repository;

namespace ProductService.CQRS.Commands.ProductCommands
{
    public class UpdateProductStockCommand:IRequest<List<Product>>
    {
       public List<UpdateProductStockDto> ProductsDto { get; set; } = new List<UpdateProductStockDto>();
        public bool IsRestore { get; set; } = false;
    }
    public class UpdateProductStockCommandHandler : IRequestHandler<UpdateProductStockCommand, List<Product>>
    {
        private readonly IRepository<Product> _repository;
        public UpdateProductStockCommandHandler(IRepository<Product> repository)
        {
            _repository = repository;
        }
        public async Task<List<Product>> Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
        {
            var products = new List<Product>();
            if (request.IsRestore)
            {
                foreach (var item in request.ProductsDto)
                {
                    var product = await _repository.GetByIdAsync<Product>(item.Id);
                    if (product != null)
                    {
                        product.Stock += item.Stock;
                        _repository.Update<Product>(product);
                    }
                    products.Add(product);
                }
                return products;
            }
            else
            {
                foreach (var item in request.ProductsDto)
                {
                    var product = await _repository.GetByIdAsync<Product>(item.Id);
                    if (product != null)
                    {
                        product.Stock -= item.Stock;
                        _repository.Update<Product>(product);
                    }
                    products.Add(product);
                }
            }
            return products;
        }
    }
}
