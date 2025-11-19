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
                    PasswordHash = dto.Password,
                    CreateAt = DateTime.UtcNow,
                    RoleId = dto.IdRole
                });
                await _context.SaveChangesAsync();

                var lastUser = await _context.Users
                    .OrderByDescending(u => u.ID)
                    .FirstOrDefaultAsync();

                var user = new UserDto
                {
                    ID = lastUser.ID,
                    Name = lastUser.Name,
                    Email = lastUser.Email,
                    IdRole = lastUser.RoleId
                };
                return user;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<UserDto> GetUserByIdAsync(string id)
        {
            try
            {
                Models.User user = await _context.Users.FirstAsync(x => x.ID == Guid.Parse(id));

                UserDto userDto = new UserDto
                {
                    ID = user.ID,
                    Name = user.Name,
                    Email = user.Email
                };

                if (user == null)
                    throw new Exception("User not found");

                return userDto;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            try
            {
                List<Models.User> lstUser = await _context.Users.ToListAsync() ?? throw new Exception("User not found");
                List<UserDto> lstUserDto = new List<UserDto>();

                foreach (var user in lstUser)
                {
                    lstUserDto.Add(new UserDto
                    {
                        ID = user.ID,
                        Name = user.Name,
                        Email = user.Email
                    });
                }

                return lstUserDto;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
    }
}
