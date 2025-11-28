using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Module.Products.Models
{
    public class Store
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }

        // Relación 1 -> Muchos con Product
        public List<Product> Products { get; set; } = new();

    }
}
