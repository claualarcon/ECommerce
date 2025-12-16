using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(
        int productId,
        IFormFile file
    )
        {
            if (file == null || file.Length == 0)
                return BadRequest("Archivo inválido");

            var uploadsPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads/products"
            );

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var image = new ProductImage
            {
                ProductId = productId,
                ImageUrl = $"/uploads/products/{fileName}",
                AltText = file.FileName
            };

            _db.ProductImages.Add(image);
            await _db.SaveChangesAsync();

            return Ok(image);
        }
    }
}
