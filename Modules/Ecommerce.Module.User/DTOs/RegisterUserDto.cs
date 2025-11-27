namespace Ecommerce.Module.User.DTOs
{
    public class RegisterUserDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public RoleDto Role { get; set; }
    }
}
