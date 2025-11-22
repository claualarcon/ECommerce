using Ecommerce.Module.User.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Module.User.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _cityService.GetAllAsync();

            if (response == null || response.Count == 0)
            {
                return NoContent();
            }

            return Ok(response);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _cityService.GetById(id);

            if (response == null)
            {
                return NoContent();
            }

            return Ok(response);
        }

        [HttpGet("GetAllByProvince/{id}")]
        public async Task<IActionResult> GetAllByProvince(int id)
        {
            var response = await _cityService.GetAllByProvince(id);

            if (response == null)
            {
                return NoContent();
            }

            return Ok(response);
        }

    }
}
