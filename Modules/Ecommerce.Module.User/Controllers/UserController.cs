using Ecommerce.Module.User.DTOs;
using Ecommerce.Module.User.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Module.User.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;        
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            try
            {
                RegisterUserDto user = await _userService.CreateUserAsync(dto);
                
                if (user == null)
                    return BadRequest(new { message = "User could not be created." });

                return Created($"/api/user/{user.Id}", user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(422, new { error = ex.Message });
            }
        }

        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }
            return Ok(user);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            List<UserDto> lstUser = await _userService.GetAllAsync();

            if (lstUser == null || lstUser.Count() == 0)
            {
                return NotFound(new { message = "User not found." });
            }
            return Ok(lstUser);
        }
    }
}
