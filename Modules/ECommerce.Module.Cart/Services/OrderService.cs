using ECommerce.Module.Cart.Data;
using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Enums;
using ECommerce.Module.Cart.Models;
using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using Ecommerce.Module.User.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Module.Cart.Services
{
    public class OrderService : IOrderService
    {
        private readonly CartDbContext _cartContext;
        private readonly ProductsDbContext _productsContext;
        private readonly UserDbContext _userContext;

        public OrderService(
            CartDbContext cartContext,
            ProductsDbContext productsContext,
            UserDbContext userContext)
        {
            _cartContext = cartContext;
            _productsContext = productsContext;
            _userContext = userContext;
        }

        public async Task<OrderDto> CreateOrderFromCartAsync(Guid userId)
        {
            // Obtener el carrito del usuario
            var cart = await _cartContext.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                throw new InvalidOperationException("El carrito está vacío");

            // Validar stock de todos los items
            foreach (var item in cart.Items)
            {
                var product = await _productsContext.Products.FindAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"El producto con ID {item.ProductId} no existe");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Stock insuficiente para el producto {product.Name}. Stock disponible: {product.Stock}");
            }

            // Calcular total
            decimal totalAmount = cart.Items.Sum(item => item.Price * item.Quantity);

            // Generar número de orden único
            string orderNumber = await GenerateOrderNumberAsync();

            // Crear la orden
            var order = new Order
            {
                UserId = userId,
                OrderNumber = orderNumber,
                Status = OrderStatus.Pending,
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _cartContext.Orders.Add(order);
            await _cartContext.SaveChangesAsync();

            // Crear los items de la orden y actualizar stock
            foreach (var cartItem in cart.Items)
            {
                var product = await _productsContext.Products.FindAsync(cartItem.ProductId);
                
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Price
                };

                _cartContext.OrderItems.Add(orderItem);

                // Actualizar stock del producto
                if (product != null)
                {
                    product.Stock -= cartItem.Quantity;
                }
            }

            // Limpiar el carrito
            _cartContext.CartItems.RemoveRange(cart.Items);
            cart.UpdatedAt = DateTime.UtcNow;

            await _cartContext.SaveChangesAsync();
            await _productsContext.SaveChangesAsync();

            // Retornar la orden creada
            return await GetOrderByIdAsync(order.Id) ?? throw new InvalidOperationException("Error al crear la orden");
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId)
        {
            var order = await _cartContext.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return null;

            // Obtener información del usuario
            var user = await _userContext.Users.FindAsync(order.UserId);

            var orderDto = new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                UserName = user != null ? $"{user.Name} {user.LastName}" : "Usuario no encontrado",
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Items = new List<OrderItemDto>()
            };

            foreach (var item in order.Items)
            {
                var product = await _productsContext.Products.FindAsync(item.ProductId);
                orderDto.Items.Add(new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = product?.Name ?? "Producto no encontrado",
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            return orderDto;
        }

        public async Task<List<OrderDto>> GetOrdersByUserIdAsync(Guid userId)
        {
            var orders = await _cartContext.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var user = await _userContext.Users.FindAsync(userId);
            string userName = user != null ? $"{user.Name} {user.LastName}" : "Usuario no encontrado";

            var ordersDto = new List<OrderDto>();

            foreach (var order in orders)
            {
                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    UserId = order.UserId,
                    UserName = userName,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    Items = new List<OrderItemDto>()
                };

                foreach (var item in order.Items)
                {
                    var product = await _productsContext.Products.FindAsync(item.ProductId);
                    orderDto.Items.Add(new OrderItemDto
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = product?.Name ?? "Producto no encontrado",
                        Quantity = item.Quantity,
                        Price = item.Price
                    });
                }

                ordersDto.Add(orderDto);
            }

            return ordersDto;
        }

        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _cartContext.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var ordersDto = new List<OrderDto>();

            foreach (var order in orders)
            {
                var user = await _userContext.Users.FindAsync(order.UserId);
                string userName = user != null ? $"{user.Name} {user.LastName}" : "Usuario no encontrado";

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    UserId = order.UserId,
                    UserName = userName,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    Items = new List<OrderItemDto>()
                };

                foreach (var item in order.Items)
                {
                    var product = await _productsContext.Products.FindAsync(item.ProductId);
                    orderDto.Items.Add(new OrderItemDto
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = product?.Name ?? "Producto no encontrado",
                        Quantity = item.Quantity,
                        Price = item.Price
                    });
                }

                ordersDto.Add(orderDto);
            }

            return ordersDto;
        }

        public async Task<OrderDto?> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, Guid updatedBy, int roleId)
        {
            // Validar que el usuario tenga rol Admin (1) o Vendor (2)
            if (roleId != 1 && roleId != 2)
                throw new UnauthorizedAccessException("Solo los administradores y vendedores pueden cambiar el estado de las órdenes");

            var order = await _cartContext.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return null;

            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;

            await _cartContext.SaveChangesAsync();

            return await GetOrderByIdAsync(orderId);
        }

        public async Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatus status)
        {
            var orders = await _cartContext.Orders
                .Include(o => o.Items)
                .Where(o => o.Status == status)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var ordersDto = new List<OrderDto>();

            foreach (var order in orders)
            {
                var user = await _userContext.Users.FindAsync(order.UserId);
                string userName = user != null ? $"{user.Name} {user.LastName}" : "Usuario no encontrado";

                var orderDto = new OrderDto
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    UserId = order.UserId,
                    UserName = userName,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt,
                    Items = new List<OrderItemDto>()
                };

                foreach (var item in order.Items)
                {
                    var product = await _productsContext.Products.FindAsync(item.ProductId);
                    orderDto.Items.Add(new OrderItemDto
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = product?.Name ?? "Producto no encontrado",
                        Quantity = item.Quantity,
                        Price = item.Price
                    });
                }

                ordersDto.Add(orderDto);
            }

            return ordersDto;
        }

        private async Task<string> GenerateOrderNumberAsync()
        {
            string prefix = "ORD";
            string date = DateTime.UtcNow.ToString("yyyyMMdd");
            string sequence = "001";

            // Buscar la última orden del día
            var lastOrder = await _cartContext.Orders
                .Where(o => o.OrderNumber.StartsWith($"{prefix}-{date}"))
                .OrderByDescending(o => o.OrderNumber)
                .FirstOrDefaultAsync();

            if (lastOrder != null)
            {
                // Extraer el número de secuencia y aumentar
                string lastSequence = lastOrder.OrderNumber.Split('-').Last();
                if (int.TryParse(lastSequence, out int lastNum))
                {
                    sequence = (lastNum + 1).ToString("D3");
                }
            }

            return $"{prefix}-{date}-{sequence}";
        }
    }
}
