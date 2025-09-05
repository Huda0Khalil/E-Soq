using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Data.DTO;
using OrderService.Data.Entities;
using OrderService.Services;
using System.Security.Claims;

namespace OrderService.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [Authorize(Roles = "Admin")]

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            if (orders == null || orders.Count == 0)
            {
                return NotFound("No orders found.");
            }
            return Ok(orders);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetOrdersByUserId(Guid userId)
        {
            var orders = await _orderService.GetOrdersByUserIdAsync(userId);
            if (orders == null || orders.Count == 0)
            {
                return NotFound("No orders found for this user.");
            }
            return Ok(orders);
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderById([FromRoute]Guid orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return NotFound("Order not found.");
            }
            return Ok(order);
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> PlaceOrder(Guid userId, [FromForm]ShippingDto shippingDto)
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].ToString();
                var orderAfter = await _orderService.PlaceOrderAsync(userId,shippingDto,token);
                return Ok(orderAfter);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        //cancel order
        //take the order id then change the status of the order to cancelled then  and search inside outboxMessage table for this order and change IsRevert to true and publish to false 
        [HttpPut("CancelOrder/{orderId}")]
        public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);
                if (order == null)
                {
                    return NotFound("Order not found.");
                }

                order.Status = OrderStatus.Cancelled; // Assuming you have a Status property in your Order entity
                await _orderService.CancelOrder(orderId);

                return Ok(order);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]

        [HttpPut]
        public async Task<IActionResult> ChangeStatus(Guid orderId, OrderStatus status)
        {
            try
            {
                var orderUpdate = await _orderService.ChangeStatusOrder(orderId,status);
                if (orderUpdate == null)
                {
                    return NotFound("Order not found.");
                }
                return Ok(orderUpdate);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
