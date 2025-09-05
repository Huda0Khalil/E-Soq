using OrderService.Data.DTO;

namespace OrderService.Services.HttpClients.Interfaces
{
    public interface IProductServiceClient
    {
        Task<ProductDto?> GetProductByIdAsync(Guid productId);
        Task<bool> UpdateProductStockAsync(List<UpdateProductStockDto> productStockDtos, bool isRestore);

    }
}
