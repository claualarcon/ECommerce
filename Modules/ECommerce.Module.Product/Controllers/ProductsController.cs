using ECommerce.Module.Products.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Module.Products.Models;
using ECommerce.Module.Products.DTOs;


namespace ECommerce.Module.Products.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("GetCategories")]
        public IActionResult GetCategories() => Ok(_service.GetCategories());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _service.GetByIdDto(id);  // Usamos el DTO para evitar ciclos
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            var created = _service.Create(product);
            return Created($"api/products/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product product)
        {
            var updated = _service.Update(id, product);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool result = _service.Delete(id);
            return result ? NoContent() : NotFound();
        }
    }
}
