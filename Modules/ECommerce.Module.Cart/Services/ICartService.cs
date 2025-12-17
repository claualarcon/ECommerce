using ECommerce.Module.Cart.DTOs;

namespace ECommerce.Module.Cart.Services
{
    public interface ICartService
    {
        Task<CartDto?> GetCartByUserIdAsync(Guid userId);
        Task<CartItemDto> AddItemToCartAsync(Guid userId, int productId, int quantity);
        Task<CartItemDto?> UpdateCartItemQuantityAsync(int cartItemId, int quantity);
        Task<bool> RemoveCartItemAsync(int cartItemId);
        Task<bool> ClearCartAsync(Guid userId);
    }
}
