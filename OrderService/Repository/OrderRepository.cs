using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Data.Entities;

namespace OrderService.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<List<Order>> GetAllOrdersAsync()
        {
            try
            {
                var orders = _context.Orders.
                               Include(o => o.Items)
                               .ToListAsync();
                return orders;
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
                throw new Exception("An error occurred while retrieving the orders.", ex);

            }
        }
        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            try
            {
                var order = await _context.Orders
                               .Include(o => o.Items)
                               .Where(o => o.Id == orderId)
                               .FirstOrDefaultAsync();
                return order;
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
                throw new Exception("An error occurred while retrieving the order.", ex);

            }
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(Guid userId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            try
            {
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
                return order;
            }
            catch (DbUpdateException ex)
            {
                // Handle the exception as needed
                throw new Exception("An error occurred while creating the order.", ex);

            }
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(Guid orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Order> ChangeStatusOrder(Guid orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            order.Status = status;
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }

}
