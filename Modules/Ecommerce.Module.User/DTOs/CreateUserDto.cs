namespace Ecommerce.Module.User.DTOs
{
    public class CreateUserDto
    {
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmailConfirmed { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public string? BillingAddress2 { get; set; } = string.Empty;
        public string? PostalCode { get; set; } = string.Empty;
        public int? IdCountry { get; set; } = null;
        public int? IdProvince { get; set; } = null;
        public int? IdCity { get; set; } = null;
        public int IdRole { get; set; } = 1;
    }
}

