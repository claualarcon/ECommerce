using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(CreateUserDto dto);

    }
}

