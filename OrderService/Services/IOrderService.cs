using OrderService.Data.DTO;
using OrderService.Data.Entities;

namespace OrderService.Services
{
    public interface IOrderService
    {
        Task<Order> PlaceOrderAsync(Guid userId,ShippingDto shippingDto, string token);
        Task<Order> PlaceOrderAsync(Order order);

        Task<List<Order>> GetOrdersByUserIdAsync(Guid userId);
        Task<Order?> GetOrderByIdAsync(Guid orderId);
        Task CancelOrder(Guid orderId);
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order> ChangeStatusOrder(Guid orderId, OrderStatus status);

    }
}
