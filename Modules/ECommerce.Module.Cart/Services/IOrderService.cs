using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Enums;

namespace ECommerce.Module.Cart.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderFromCartAsync(Guid userId);
        Task<OrderDto?> GetOrderByIdAsync(int orderId);
        Task<List<OrderDto>> GetOrdersByUserIdAsync(Guid userId);
        Task<List<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto?> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus, Guid? updatedBy, int? roleId);
        Task<List<OrderDto>> GetOrdersByStatusAsync(OrderStatus status);
    }
}
