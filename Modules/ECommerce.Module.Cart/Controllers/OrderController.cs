using ECommerce.Module.Cart.DTOs;
using ECommerce.Module.Cart.Enums;
using ECommerce.Module.Cart.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Module.Cart.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private Guid? GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst("sub")?.Value 
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                return null;

            return userId;
        }

        private int? GetRoleIdFromToken()
        {
            var roleIdClaim = User.FindFirst("roleId")?.Value 
                ?? User.FindFirst("RoleId")?.Value;

            if (string.IsNullOrEmpty(roleIdClaim) || !int.TryParse(roleIdClaim, out int roleId))
                return null;

            return roleId;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder()
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var order = await _orderService.CreateOrderFromCartAsync(userId.Value);
                return Created($"/api/orders/{order.Id}", order);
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

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var roleId = GetRoleIdFromToken();
                
                // Si es Admin (1) o Vendor (2), retornar todas las órdenes
                // Si no, retornar solo las del usuario
                List<OrderDto> orders;
                if (roleId.HasValue && (roleId.Value == 1 || roleId.Value == 2))
                {
                    orders = await _orderService.GetAllOrdersAsync();
                }
                else
                {
                    orders = await _orderService.GetOrdersByUserIdAsync(userId.Value);
                }

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                    return NotFound(new { message = "Orden no encontrada" });

                var roleId = GetRoleIdFromToken();
                // Si no es Admin/Vendor, solo puede ver sus propias órdenes
                if (!roleId.HasValue || (roleId.Value != 1 && roleId.Value != 2))
                {
                    if (order.UserId != userId.Value)
                        return Forbid();
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            var roleId = GetRoleIdFromToken();
            if (!roleId.HasValue)
                return Unauthorized(new { message = "Rol no encontrado en el token" });

            try
            {
                var order = await _orderService.UpdateOrderStatusAsync(id, dto.Status, userId.Value, roleId.Value);
                if (order == null)
                    return NotFound(new { message = "Orden no encontrada" });

                return Ok(order);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetOrdersByStatus(int status)
        {
            var userId = GetUserIdFromToken();
            if (!userId.HasValue)
                return Unauthorized(new { message = "Usuario no autenticado" });

            var roleId = GetRoleIdFromToken();
            if (!roleId.HasValue || (roleId.Value != 1 && roleId.Value != 2))
                return StatusCode(403, new { message = "Solo administradores y vendedores pueden filtrar órdenes por estado" });

            try
            {
                if (!Enum.IsDefined(typeof(OrderStatus), status))
                    return BadRequest(new { message = "Estado de orden inválido" });

                var orders = await _orderService.GetOrdersByStatusAsync((OrderStatus)status);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
