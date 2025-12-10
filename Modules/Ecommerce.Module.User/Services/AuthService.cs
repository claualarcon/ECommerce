using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Ecommerce.Module.User.Services.Security;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Module.User.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserDbContext _context;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtService _jwtService;

        public AuthService(UserDbContext context, PasswordHasher passwordHasher, JwtService jwtService)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return null;

            if (!_passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                return null;

            string token = _jwtService.GenerateToken(
                user.ID.ToString(),
                user.Email
            );

            return new LoginResponseDto
            {
                Id = user.ID.ToString(),
                Email = user.Email,
                Token = token,
                IdRole = user.RoleId
            };
        }
    }
}
