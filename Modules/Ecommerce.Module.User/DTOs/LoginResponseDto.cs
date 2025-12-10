namespace Ecommerce.Module.User.DTOs
{
    public class LoginResponseDto
    {
        public string Id { get; set; }
        public string Email { get; set; } = null!;
        public string Token { get; set; }
        public int IdRole { get; set; }
    }
}
