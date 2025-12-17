using ECommerce.Module.Cart.Data;
using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Models;
using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using Microsoft.EntityFrameworkCore;
using CartModel = ECommerce.Module.Cart.Models.Cart;

namespace ECommerce.Module.Cart.Services
{
    public class CartService : ICartService
    {
        private readonly CartDbContext _cartContext;
        private readonly ProductsDbContext _productsContext;

        public CartService(CartDbContext cartContext, ProductsDbContext productsContext)
        {
            _cartContext = cartContext;
            _productsContext = productsContext;
        }

        public async Task<CartDto?> GetCartByUserIdAsync(Guid userId)
        {
            var cart = await _cartContext.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return null;

            return await MapCartToDtoAsync(cart);
        }

        private async Task<CartDto> MapCartToDtoAsync(CartModel cart)
        {
            var cartDto = new CartDto
            {
                Id = cart.Id,
                UserId = cart.UserId,
                CreatedAt = cart.CreatedAt,
                Items = new List<CartItemDto>()
            };

            foreach (var item in cart.Items)
            {
                var product = await _productsContext.Products.FindAsync(item.ProductId);
                cartDto.Items.Add(new CartItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = product?.Name ?? "Producto no encontrado",
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            return cartDto;
        }

        public async Task<CartItemDto> AddItemToCartAsync(Guid userId, int productId, int quantity)
        {
            // Validar que el producto existe y tiene stock
            var product = await _productsContext.Products.FindAsync(productId);
            if (product == null)
                throw new InvalidOperationException("El producto no existe");

            if (product.Stock < quantity)
                throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {product.Stock}");

            // Obtener o crear el carrito del usuario
            var cart = await _cartContext.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new CartModel
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _cartContext.Carts.Add(cart);
                await _cartContext.SaveChangesAsync();
            }

            // Verificar si el producto ya está en el carrito
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                // Actualizar cantidad si ya existe
                var newQuantity = existingItem.Quantity + quantity;
                if (product.Stock < newQuantity)
                    throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {product.Stock}");

                existingItem.Quantity = newQuantity;
                existingItem.Price = product.Price; // Actualizar precio por si cambió
            }
            else
            {
                // Agregar nuevo item
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    Price = product.Price
                };
                _cartContext.CartItems.Add(cartItem);
                cart.Items.Add(cartItem);//agrego para solucionar error 400
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _cartContext.SaveChangesAsync();

            // Retornar el item actualizado o creado
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            return new CartItemDto
            {
                Id = item!.Id,
                ProductId = item.ProductId,
                ProductName = product.Name ?? "Producto",
                Quantity = item.Quantity,
                Price = item.Price
            };
        }

        public async Task<CartItemDto?> UpdateCartItemQuantityAsync(int cartItemId, int quantity)
        {
            if (quantity <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor a 0");

            var cartItem = await _cartContext.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId);

            if (cartItem == null)
                return null;

            // Validar stock
            var product = await _productsContext.Products.FindAsync(cartItem.ProductId);
            if (product == null)
                throw new InvalidOperationException("El producto no existe");

            if (product.Stock < quantity)
                throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {product.Stock}");

            cartItem.Quantity = quantity;
            cartItem.Price = product.Price; // Actualizar precio por si cambió

            if (cartItem.Cart != null)
            {
                cartItem.Cart.UpdatedAt = DateTime.UtcNow;
            }

            await _cartContext.SaveChangesAsync();

            return new CartItemDto
            {
                Id = cartItem.Id,
                ProductId = cartItem.ProductId,
                ProductName = product.Name ?? "Producto",
                Quantity = cartItem.Quantity,
                Price = cartItem.Price
            };
        }

        public async Task<bool> RemoveCartItemAsync(int cartItemId)
        {
            var cartItem = await _cartContext.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId);

            if (cartItem == null)
                return false;

            if (cartItem.Cart != null)
            {
                cartItem.Cart.UpdatedAt = DateTime.UtcNow;
            }

            _cartContext.CartItems.Remove(cartItem);
            await _cartContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearCartAsync(Guid userId)
        {
            var cart = await _cartContext.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return false;

            _cartContext.CartItems.RemoveRange(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;
            await _cartContext.SaveChangesAsync();

            return true;
        }
    }
}
