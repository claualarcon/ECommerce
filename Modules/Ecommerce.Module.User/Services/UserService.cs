using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Ecommerce.Module.User.Services
{

    public class UserService : IUserService
    {
        private readonly UserDbContext _context;

        public UserService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
        {
            try
            {
                var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email);

                if (existingUser != null)
                    throw new Exception("User ready exist");

                await _context.Users.AddAsync(new Models.User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = "",
                    CreateAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                
                var lastUser = await _context.Users
                    .OrderByDescending(u => u.ID)
                    .FirstOrDefaultAsync();

                var user = new UserDto
                {
                    ID = lastUser.ID,
                    Name = lastUser.Name,
                    Email = lastUser.Email
                };
                return user;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public Task<UserDto> GetUserByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
