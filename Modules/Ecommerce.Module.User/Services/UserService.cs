using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;


namespace Ecommerce.Module.User.Services
{

    public class UserService : IUserService
    {
        private readonly UserDbContext _context;
        private readonly Security.PasswordHasher _passwordHasher = new Security.PasswordHasher();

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

                if(!ConfirmEmail(dto.Email, dto.EmailConfirmed))
                {
                    throw new Exception("Emails do not match");
                }
                   

                var passwordHasher = _passwordHasher.HashPassword(dto.Password); ;

                await _context.Users.AddAsync(new Models.User
                {
                    Name = dto.Name,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PasswordHash = passwordHasher,
                    PhoneNumber = dto.PhoneNumber,
                    BillingAddress = dto.BillingAddress,
                    BillingAddress2 = dto.BillingAddress2,
                    PostalCode = dto.PostalCode,
                    IdCountry = dto.IdCountry,
                    IdProvince = dto.IdProvince,
                    IdCity = dto.IdCity,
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

        private bool ConfirmEmail(string email, string emailConfirmed)
        {
            return email == emailConfirmed;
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
