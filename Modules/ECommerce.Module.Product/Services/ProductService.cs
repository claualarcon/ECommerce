using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.DTOs;
using ECommerce.Module.Products.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Module.Products.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductsDbContext _db;

        public ProductService(ProductsDbContext db)
        {
            _db = db;
        }

        public IEnumerable<ProductDto> GetAll()
        {
            return _db.Products
                .Include(p => p.Images)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock,
                    Images = p.Images.Select(i => new ProductImageDto
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl
                    }).ToList()
                })
                .AsNoTracking()
                .ToList();
        }

        public ProductDto? GetByIdDto(int id)
        {
            var product = _db.Products
                .Include(p => p.Images)
                .AsNoTracking()
                .FirstOrDefault(p => p.Id == id);

            if (product is null)
                return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                Images = product.Images.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl ?? ""
                }).ToList()
            };
        }

        public Product Create(Product product)
        {
            _db.Products.Add(product);
            _db.SaveChanges();
            return product;
        }

        public Product? Update(int id, Product product)
        {
            var original = _db.Products.Find(id);
            if (original is null)
                return null;

            original.Name = product.Name;
            original.Description = product.Description;
            original.Price = product.Price;
            original.Stock = product.Stock;
            original.CategoryId = product.CategoryId;

            _db.SaveChanges();
            return original;
        }

        public bool Delete(int id)
        {
            var product = _db.Products.Find(id);
            if (product is null)
                return false;

            _db.Products.Remove(product);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<CategoryDto> GetCategories()
        {
            return _db.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .AsNoTracking()
                .ToList();
        }
    }
}
