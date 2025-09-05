using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Data.DTO;
using OrderService.Data.Entities;
using OrderService.Repository;
using OrderService.Services.HttpClients.Interfaces;
using OrderService.Services.RabbitMq;
using System.Text.Json;

namespace OrderService.Services
{
    public class OrderManagementService : IOrderService
    {
        private readonly ICartServiceClient _cartService;
        private readonly IProductServiceClient _productService;
        private readonly IOrderRepository _orderRepository;
        private readonly ApplicationDbContext _context;
        private readonly RabbitMqProducerService _rabbitMqProducer;

        public OrderManagementService(ICartServiceClient cartService, IProductServiceClient productService, IOrderRepository orderRepository, ApplicationDbContext context, RabbitMqProducerService rabbitMqProducer)
        {
            _cartService = cartService;
            _productService = productService;
            _orderRepository = orderRepository;
            _context = context;
            _rabbitMqProducer = rabbitMqProducer;
        }

        public async Task CancelOrder(Guid orderId)
        {
            // This method is not implemented in the original code.
            // You can implement the logic to cancel an order here.
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            if(order == null)
            {
                throw new Exception("Order not found");
            }
            else
            {
                var orderInOutboxMessage = _context.OutboxMessages
                  .FromSqlRaw(@"
                SELECT *
                FROM ""OutboxMessages""
                WHERE ""Payload""::json->'order'->>'Id' = {0}", orderId.ToString())
                  .FirstOrDefault();
                if (orderInOutboxMessage == null)
                {
                    throw new Exception("Order not found");
                }
                else
                {
                    var jsonDoc = JsonDocument.Parse(orderInOutboxMessage.Payload);
                    var jsonElement = jsonDoc.RootElement;
                    // Convert to a mutable dictionary
                    var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(orderInOutboxMessage.Payload);

                    // Change IsRevert to true
                    dict["IsRevert"] = true;

                    // Serialize back
                    orderInOutboxMessage.Payload = JsonSerializer.Serialize(dict);

                    await _context.SaveChangesAsync();
                    order.Status = OrderStatus.Cancelled;
                    await _orderRepository.UpdateOrderAsync(order);
                    orderInOutboxMessage.Published = false;
                    _context.OutboxMessages.Update(orderInOutboxMessage);
                    await _context.SaveChangesAsync();
                }
            }
               

        }

        public Task<Order> ChangeStatusOrder(Guid orderId, OrderStatus status)
        {
            var orderUpdate = _orderRepository.ChangeStatusOrder(orderId,status);
            return orderUpdate;
        }

        public Task<List<Order>> GetAllOrdersAsync()
        {
            var orders = _orderRepository.GetAllOrdersAsync();
            if (orders == null)
            {
                throw new Exception("No orders found for this user");
            }
            return orders;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(orderId);
            return order;
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(Guid userId)
        {
            var orders = await _orderRepository.GetOrdersByUserIdAsync(userId);
            if (orders == null)
            {
                throw new Exception("No orders found for this user");
            }
            return orders;
        }

        public async Task<Order> PlaceOrderAsync(Order order)
        {
            order.Status = OrderStatus.Pending;
            var createdOrder = await _orderRepository.CreateOrderAsync(order);
            var messageJson = JsonSerializer.Serialize(createdOrder);
            await _rabbitMqProducer.PublishMessageAsync<Order>(messageJson);

            throw new NotImplementedException();
        }
        public async Task<Order> PlaceOrderAsync(Guid userId, ShippingDto shippingDto, string token)
        {
            var cart = await _cartService.GetCartAsync(userId,token);
            if (cart == null || cart.Items.Count == 0)
            {
                throw new Exception("Cart is empty");
            }
            var totalPrice = 0.0;
            var orderItems = new List<OrderItem>();

            foreach (var item in cart.Items)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if (product == null)
                {
                    throw new Exception($"Product with id {item.ProductId} not found");
                }
                if (product.Stock < item.Quantity)
                {
                    throw new Exception($"Not enough quantity for product {product.Name}");
                }
                totalPrice += product.Price * item.Quantity;
                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    Price = (decimal)product.Price
                });
                //we want to reduce the stock of the product
            }
            //if user choose to pay cash on delivery, status will be confirmed
            //if user choose to pay with card, status will be pending and we will use paymentService to confirmed or cancel the order
            // under code if user choose to pay cash on delivery
            var order = new Order
            {
                UserId = userId,
                UserName = shippingDto.UserName,
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                RecipientName = shippingDto.RecipientName,
                Address = shippingDto.Address,
                City = shippingDto.City,
                Country = shippingDto.Country,
                PhoneNumber = shippingDto.PhoneNumber,
                paymentMethod = shippingDto.PaymentMethod,
                Items = orderItems
            };

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                 order = await _orderRepository.CreateOrderAsync(order);
                _context.OutboxMessages.AddAsync(new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    EventType = "OrderCreated",
                    Payload = JsonSerializer.Serialize(new
                    {
                        order,
                        IsRevert = false
                    }),
                    Published = false,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return order;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return null;
            }
        

            //    //Check::
            //    // 1. Get the cart for the user
            //    // 2. Check if the cart is empty
            //    // 3. Calculate the total price
            //    // 4. Create an order
            //    // 5. Save the order to the database
            //    // 6. Clear the cart
            //    // 7. Return the order
            //    // Note: This is a simplified version. In a real-world application, you would also handle exceptions and edge cases.

            //    // For example, you might want to check if the products in the cart are still available before placing the order.
            //    // You might also want to handle payment processing, order confirmation, etc.


            //throw new NotImplementedException();
        }
        //public async Task<Order> PlaceOrderAsync(Guid userId, string? paymentMethod)
        //{
        //    var cart = await _cartService.GetCartAsync(userId);
        //    if (cart == null || cart.Items.Count == 0)
        //    {
        //        throw new Exception("Cart is empty");
        //    }
        //    var totalPrice = 0.0;
        //    var orderItems = new List<OrderItem>();

        //    foreach (var item in cart.Items)
        //    {
        //        var product = await _productService.GetProductByIdAsync(item.ProductId);
        //        if (product == null)
        //        {
        //            throw new Exception($"Product with id {item.ProductId} not found");
        //        }
        //        if (product.Stock < item.Quantity)
        //        {
        //            throw new Exception($"Not enough quantity for product {product.Name}");
        //        }
        //        totalPrice += product.Price * item.Quantity;
        //        orderItems.Add(new OrderItem
        //        {
        //            ProductId = product.Id,
        //            ProductName = product.Name,
        //            Quantity = item.Quantity,
        //            Price = (decimal)product.Price
        //        });
        //        //we want to reduce the stock of the product
        //    }
        //    //if user choose to pay cash on delivery, status will be confirmed
        //    //if user choose to pay with card, status will be pending and we will use paymentService to confirmed or cancel the order
        //    // under code if user choose to pay cash on delivery
        //    var order = new Order
        //    {
        //        UserId = userId,
        //        TotalPrice = totalPrice,
        //        CreatedAt = DateTime.UtcNow,
        //        Status = OrderStatus.Confirmed,
        //        //paymentMethod = paymentMethod,
        //        Items = orderItems
        //    };
        //    // Save the order to the database
        //    bool orderCreated = false;
        //    bool stockUpdated = false;
        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        var order0 = await _orderRepository.CreateOrderAsync(order);
        //        _context.OutboxMessages.AddAsync(new OutboxMessage
        //        {
        //            Id = Guid.NewGuid(),
        //            EventType = "OrderCreated",
        //            Payload = JsonSerializer.Serialize(order),
        //            Published = false,
        //            CreatedAt = DateTime.UtcNow
        //        });
        //        await _context.SaveChangesAsync();
        //        await transaction.CommitAsync();
        //        orderCreated = true;
        //        // uppdate stock of the product+9-
        //        //convert order.Items to List<UpdateProductStockDto>
        //        //var updateProductStocks = order.Items.Select(item => new UpdateProductStockDto
        //        //{
        //        //    Id = item.ProductId,
        //        //    Stock = item.Quantity
        //        //}).ToList();
        //        //stockUpdated = await _productService.UpdateProductStockAsync(updateProductStocks, false);
        //        await _cartService.ClearCartAsync(userId);
        //        await transaction.CommitAsync(); // ✅ Commit all changes if successful

        //        return order;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Rollback the order creation if it was successful
        //        if (orderCreated)
        //        {
        //            await transaction.RollbackAsync();
        //            await _orderRepository.DeleteOrderAsync(order.Id);
        //        }
        //        // Rollback the stock update if it was successful
        //        if (stockUpdated)
        //        {
        //            // Revert the stock update
        //            var revertProductStocks = order.Items.Select(item => new UpdateProductStockDto
        //            {
        //                Id = item.ProductId,
        //                Stock = item.Quantity
        //            }).ToList();
        //            await _productService.UpdateProductStockAsync(revertProductStocks, true);
        //        }


        //        // Handle the exception as needed
        //        throw new Exception("An error occurred while placing the order.", ex);
        //    }


        //    //    //Check::
        //    //    // 1. Get the cart for the user
        //    //    // 2. Check if the cart is empty
        //    //    // 3. Calculate the total price
        //    //    // 4. Create an order
        //    //    // 5. Save the order to the database
        //    //    // 6. Clear the cart
        //    //    // 7. Return the order
        //    //    // Note: This is a simplified version. In a real-world application, you would also handle exceptions and edge cases.

        //    //    // For example, you might want to check if the products in the cart are still available before placing the order.
        //    //    // You might also want to handle payment processing, order confirmation, etc.


        //    //throw new NotImplementedException();
        //}
    }
    }
