namespace ECommerce.Module.Cart.DTOs
{
    public class AddCartItemDto
    {
        public Guid UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
