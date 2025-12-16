using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Ecommerce.Module.User.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Module.User.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            LoginResponseDto? result = await _authService.LoginAsync(dto);

            if (result == null)
                return Unauthorized(new { message = "Email o contraseña incorrectos" });

            return Ok(result);
        }
    }
}
