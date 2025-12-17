using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Ecommerce.Module.User.Services
{

    public class UserService : IUserService
    {
        private readonly UserDbContext _context;
        private readonly Security.PasswordHasher _passwordHasher = new();

        public UserService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<RegisterUserDto> CreateUserAsync(CreateUserDto dto)
        {
            try
            {
                var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email);

                if (existingUser != null)
                    throw new Exception("User ready exist");

                var passwordHasher = _passwordHasher.HashPassword(dto.Password); ;

                Models.User newUser = new()
                {
                    Name = dto.Name,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    PasswordHash = passwordHasher,
                    PhoneNumber = dto.PhoneNumber,
                    BillingAddress = dto.BillingAddress,
                    PostalCode = dto.PostalCode,
                    IdCountry = dto.IdCountry,
                    IdProvince = dto.IdProvince,
                    IdCity = dto.IdCity,
                    CreateAt = DateTime.UtcNow,
                    RoleId = dto.IdRole
                };

                await _context.Users.AddAsync(newUser);

                int response = await _context.SaveChangesAsync();

                if (response == 0)
                    return null;

                var lastUser = await _context.Users
                    .Include(u => u.Role)
                   .OrderByDescending(u => u.ID)
                   .FirstOrDefaultAsync();

                return new RegisterUserDto
                {
                    Id = lastUser.ID.ToString(),
                    Email = lastUser.Email,
                    FullName = lastUser.Name + " " + lastUser.LastName,
                    Role = new RoleDto
                    {
                        Id = lastUser.Role.ID,
                        Name = lastUser.Role.Name
                    }
                };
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
                Models.User user = await _context.Users
                                                .Include(x => x.Role)
                                                .Include(x => x.City)
                                                .Include(x => x.Province)
                                                .Include(x => x.Country)
                                                .FirstAsync(x => x.ID == Guid.Parse(id));

                UserDto userDto = new()
                {
                    ID = user.ID,
                    Name = user.Name,
                    LastName = user.LastName,
                    Email = user.Email,
                    Role = new RoleDto
                    {
                        Id = user.Role.ID,
                        Name = user.Role.Name
                    },
                    PhoneNumber = user.PhoneNumber,
                    BillingAddress = user.BillingAddress,
                    BillingAddress2 = user.BillingAddress2,
                    PostalCode = user.PostalCode,
                    CityDto = user.City != null ? new CityDto
                    {
                        Id = user.City.Id,
                        Name = user.City.Name
                    } : null,
                    ProvinceDto = user.Province != null ? new ProvinceDto
                    {
                        Id = user.Province.Id,
                        Name = user.Province.Name
                    } : null,
                    CountryDto = user.Country != null ? new CountryDto
                    {
                        Id = user.Country.Id,
                        Name = user.Country.Name
                    } : null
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
                List<Models.User> lstUser = await _context.Users
                                                .Include(x => x.Role)
                                                .Include(x => x.City)
                                                .Include(x => x.Province)
                                                .Include(x => x.Country)
                                                .ToListAsync() ?? throw new Exception("User not found");
                List<UserDto> lstUserDto = [];

                foreach (var user in lstUser)
                {
                    UserDto userDto = new()
                    {
                        ID = user.ID,
                        Name = user.Name,
                        LastName = user.LastName,
                        Email = user.Email,
                        Role = new RoleDto
                        {
                            Id = user.Role.ID,
                            Name = user.Role.Name
                        },
                        PhoneNumber = user.PhoneNumber,
                        BillingAddress = user.BillingAddress,
                        BillingAddress2 = user.BillingAddress2,
                        PostalCode = user.PostalCode,
                        CityDto = user.City != null ? new CityDto
                        {
                            Id = user.City.Id,
                            Name = user.City.Name
                        } : null,
                        ProvinceDto = user.Province != null ? new ProvinceDto
                        {
                            Id = user.Province.Id,
                            Name = user.Province.Name
                        } : null,
                        CountryDto = user.Country != null ? new CountryDto
                        {
                            Id = user.Country.Id,
                            Name = user.Country.Name
                        } : null
                    };

                    lstUserDto.Add(userDto);
                }

                return lstUserDto;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public async Task<bool> UpdateUserAsync(UserDto dto)
        {
            try
            {
                Models.User? user = await _context.Users
                    .Include(x => x.Role)
                    .Include(x => x.City)
                    .Include(x => x.Province)
                    .Include(x => x.Country)
                    .FirstOrDefaultAsync(x => x.ID == dto.ID);

                if (user == null)
                    return false;

                user.Name = dto.Name ?? user.Name;
                user.LastName = dto.LastName ?? user.LastName;
                user.Email = dto.Email ?? user.Email;
                user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;
                user.BillingAddress = dto.BillingAddress ?? user.BillingAddress;
                user.BillingAddress2 = dto.BillingAddress2 ?? "";
                user.PostalCode = dto.PostalCode ?? user.PostalCode;
                user.RoleId = dto.Role.Id;
                user.IdCity = dto.CityDto.Id == 0 ? user.IdCity : dto.CityDto.Id;
                user.IdProvince = dto.ProvinceDto.Id == 0 ? user.IdProvince : dto.ProvinceDto.Id;
                user.IdCountry = dto.CountryDto.Id == 0 ? user.IdCountry : dto.CountryDto.Id;

                await _context.SaveChangesAsync();
                await _context.Users
                    .Include(u => u.Role)
                    .FirstAsync(u => u.ID == user.ID);

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> UpdatePassAsync(ChangePassDto dto)
        {
            try
            {
                Models.User? user = await _context.Users.FirstOrDefaultAsync(x => x.ID == Guid.Parse(dto.Id));

                if (user == null)
                    return false;

                user.PasswordHash = _passwordHasher.HashPassword(dto.newPassword);

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                throw;
            }
        }
    }
}
