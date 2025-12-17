using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("GetCart/{userId}")]
        public async Task<IActionResult> GetCart(Guid userId)
        {
            try
            {
                var cart = await _cartService.GetCartByUserIdAsync(userId);
                if (cart == null)
                    return Ok(new CartDto 
                    { 
                        Id = 0, 
                        UserId = userId, 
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

        [HttpPost("AddItemToCart")]
        public async Task<IActionResult> AddItemToCart([FromBody] AddCartItemDto dto)
        {
            try
            {
                var item = await _cartService.AddItemToCartAsync(
                    dto.UserId,
                    dto.ProductId,
                    dto.Quantity
                );

                return Ok(item);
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

        [HttpPut("UpdateCartItemQuantity/{id}")]
        public async Task<IActionResult> UpdateCartItemQuantity(int id, [FromBody] int quantity)
        {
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

        [HttpDelete("RemoveCartItem/{id}")]
        public async Task<IActionResult> RemoveCartItem(int id)
        {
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

        [HttpDelete("ClearCart/{userId}")]
        public async Task<IActionResult> ClearCart(Guid userId)
        {
            try
            {
                var result = await _cartService.ClearCartAsync(userId);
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
