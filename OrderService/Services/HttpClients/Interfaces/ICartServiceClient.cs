using OrderService.Data.DTO;

namespace OrderService.Services.HttpClients.Interfaces
{
    public interface ICartServiceClient
    {
        public Task<CartDto> GetCartAsync(Guid userId, string token);
        public Task<bool> ClearCartAsync(Guid userId);

    }
}
