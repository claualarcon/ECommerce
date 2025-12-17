using Ecommerce.Module.User.DTOs;

namespace Ecommerce.Module.User.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(string id);
        Task<RegisterUserDto> CreateUserAsync(CreateUserDto dto);
        Task<List<UserDto>> GetAllAsync();
        Task<bool> UpdateUserAsync(UserDto dto);
        Task<bool> UpdatePassAsync(ChangePassDto dto);
    }
}

