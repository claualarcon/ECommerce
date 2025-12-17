namespace ECommerce.Module.Cart.DTOs
{
    public class CartDto
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal Total => Items.Sum(item => item.Subtotal);
        public DateTime CreatedAt { get; set; }
    }
}
