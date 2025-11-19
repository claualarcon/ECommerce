using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(string id);
        Task<UserDto> CreateUserAsync(CreateUserDto dto);
        Task<List<UserDto>> GetAllAsync();
    }
}

