using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Module.Products.Controllers
{
    [ApiController]
    [Route("api/products/{productId}/images")]
    public class ProductImagesController : ControllerBase
    {
        private readonly ProductsDbContext _db;

        public ProductImagesController(ProductsDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> AddImage(int productId, ProductImage image)
        {
            image.ProductId = productId;
            _db.ProductImages.Add(image);
            await _db.SaveChangesAsync();

            return Ok(image);
        }

        [HttpDelete("{imageId}")]
        public async Task<IActionResult> Delete(int productId, int imageId)
        {
            var img = await _db.ProductImages.FindAsync(imageId);

            if (img == null || img.ProductId != productId)
                return NotFound();

            _db.ProductImages.Remove(img);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
