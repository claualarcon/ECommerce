using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Module.Products.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductsDbContext _db;

        public ProductService(ProductsDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Product> GetAll()
            => _db.Products.AsNoTracking().ToList();

        public Product? GetById(int id)
            => _db.Products.Find(id);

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
    }
}
