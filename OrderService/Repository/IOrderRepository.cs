using OrderService.Data.Entities;

namespace OrderService.Repository
{
    public interface IOrderRepository
    {      
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(Guid orderId);
        Task<List<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<Order> CreateOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(Guid orderId);
        Task<Order> ChangeStatusOrder(Guid orderId, OrderStatus status);

    }
}
