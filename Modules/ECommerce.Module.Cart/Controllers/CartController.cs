using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Module.Cart.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private Guid? GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst("sub")?.Value 
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                return null;

            return userId;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var cart = await _cartService.GetCartByUserIdAsync(userId.Value);
                if (cart == null)
                    return Ok(new CartDto 
                    { 
                        Id = 0, 
                        UserId = userId.Value, 
                        Items = new List<CartItemDto>(),
                        CreatedAt = DateTime.UtcNow
                    });

                return Ok(cart);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItemToCart([FromBody] AddCartItemDto dto)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var cartItem = await _cartService.AddItemToCartAsync(userId.Value, dto.ProductId, dto.Quantity);
                return Ok(cartItem);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("items/{id}")]
        public async Task<IActionResult> UpdateCartItemQuantity(int id, [FromBody] int quantity)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var cartItem = await _cartService.UpdateCartItemQuantityAsync(id, quantity);
                if (cartItem == null)
                    return NotFound(new { message = "Item del carrito no encontrado" });

                return Ok(cartItem);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var result = await _cartService.RemoveCartItemAsync(id);
                if (!result)
                    return NotFound(new { message = "Item del carrito no encontrado" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var result = await _cartService.ClearCartAsync(userId.Value);
                if (!result)
                    return NotFound(new { message = "Carrito no encontrado" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
