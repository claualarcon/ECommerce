using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    }
}
