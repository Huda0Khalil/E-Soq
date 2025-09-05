using CartService.Data;
using StackExchange.Redis;
using System.Text.Json;

namespace CartService.Services
{
    public class CartManagementService : ICartService
    {
        private readonly IDatabase _database;
        public CartManagementService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task AddItemAsync(Guid userId, Guid productId, int quantity)
        {
            var cart = await GetCartAsync(userId);

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity
                });
            }

            await SaveCartAsync(userId, cart);
        }
        public async Task AddCartAsync(Guid userId, Cart cart)
        {
            await SaveCartAsync(userId, cart);
        }

        public async Task ClearCartAsync(Guid userId)
        {
            await _database.KeyDeleteAsync(GetCartKey(userId));
        }

        public async Task<Cart> GetCartAsync(Guid userId)
        {
            var data = await _database.StringGetAsync(GetCartKey(userId));
            if (data.IsNullOrEmpty)
                return new Cart { UserId = userId };

            return JsonSerializer.Deserialize<Cart>(data) ?? new Cart { UserId = userId };
        }

        public async Task RemoveItemAsync(Guid userId, Guid productId)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if(item != null)
            {
                cart.Items.Remove(item);
                await SaveCartAsync(userId, cart);
            }
        }

        public async Task UpdateQuantityAsync(Guid userId, Guid productId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                await SaveCartAsync(userId, cart);
            }
        }

        private string GetCartKey(Guid userId)
        {
            return $"cart:{userId}";
        }
        private async Task SaveCartAsync(Guid userId, Cart cart)
        {
            var serializedCart = JsonSerializer.Serialize(cart);
            await _database.StringSetAsync(GetCartKey(userId), serializedCart, TimeSpan.FromHours(24)); // Cart expires in 24h
        }
    }
}
