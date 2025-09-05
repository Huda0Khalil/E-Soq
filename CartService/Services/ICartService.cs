using CartService.Data;

namespace CartService.Services
{
    public interface ICartService
    {
        Task<Cart> GetCartAsync(Guid userId);
        Task AddItemAsync(Guid userId, Guid productId, int quantity);
        Task AddCartAsync(Guid userId, Cart cart);
        Task RemoveItemAsync(Guid userId, Guid productId);
        Task ClearCartAsync(Guid userId);
        Task UpdateQuantityAsync(Guid userId, Guid productId, int quantity);
    }
}
