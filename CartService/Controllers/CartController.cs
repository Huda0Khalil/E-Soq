using CartService.Data;
using CartService.Data.Model;
using CartService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CartService.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        public readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }
        private Guid GetUserIdFromToken()
        {
            // Try exact claim type instead of mapped one
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("User ID claim not found in token");

            return Guid.Parse(userIdClaim);
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemRequest request)
        {
            var userId = GetUserIdFromToken();
            await _cartService.AddItemAsync(userId, request.ProductId, request.Quantity);
            return Ok();
        }
        [HttpPost("addCart")]
        public async Task<IActionResult> AddCart([FromBody] Cart cart)
        
        {
            var userId = GetUserIdFromToken();
            await _cartService.AddCartAsync(userId, cart);
            return Ok();
        }
        [HttpGet("get")]
        public async Task<ActionResult<Cart>> GetCartAsync()
        {
            var userId = GetUserIdFromToken();
            var cart = await _cartService.GetCartAsync(userId);
            return Ok(cart);
        }
        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveItem([FromRoute]Guid productId)
        {
            var userId = GetUserIdFromToken();
            await _cartService.RemoveItemAsync(userId, productId);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserIdFromToken();
            await _cartService.ClearCartAsync(userId);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> ClearCart([FromBody] AddCartItemRequest request)
        {
            var userId = GetUserIdFromToken();
            await _cartService.UpdateQuantityAsync(userId, request.ProductId, request.Quantity);
            return Ok();
        }

    }
}
