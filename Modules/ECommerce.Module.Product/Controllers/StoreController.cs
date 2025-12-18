using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
    
namespace ECommerce.Module.Products.Controllers
{
    [ApiController]
    [Route("api/stores")]
    public class StoreController : ControllerBase
    {

        private readonly ProductsDbContext _db;

        public StoreController(ProductsDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Store store)
        {
            _db.Stores.Add(store);
            await _db.SaveChangesAsync();
            return Ok(store);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _db.Stores.ToListAsync());
        }
    }
}
