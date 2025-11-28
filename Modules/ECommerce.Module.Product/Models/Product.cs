using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Module.Products.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }

        // Relación con Tienda
        public int StoreId { get; set; }
        public Store? Store { get; set; } = null!;

        // Manejo de descuento
        public decimal? DiscountPercentage { get; set; }  // ejemplo: 15 = 15%

        // Imágenes del producto
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
