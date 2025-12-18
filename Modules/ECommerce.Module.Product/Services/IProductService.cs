using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Module.Products.DTOs;
using ECommerce.Module.Products.Models;

namespace ECommerce.Module.Products.Services
{
    public interface IProductService
    {
        IEnumerable<ProductDto> GetAll();
        ProductDto? GetByIdDto(int id);
        Product Create(Product product);
        Product? Update(int id, Product product);
        bool Delete(int id);
        IEnumerable<CategoryDto> GetCategories();
    }
}
