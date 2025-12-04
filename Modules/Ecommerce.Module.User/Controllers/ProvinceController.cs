using Ecommerce.Module.User.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Ecommerce.Module.User.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProvinceController : ControllerBase
    {
        private readonly IProvinceService _service;
        public ProvinceController(IProvinceService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetById(id));
        }

        [HttpGet("GetAllByCountry/{id}")]
        public async Task<IActionResult> GetAllByCountry(int id)
        {
            var response = await _service.GetAllByCountry(id);

            if (response == null)
                return NoContent();

            return Ok(response);
        }
    }
}
