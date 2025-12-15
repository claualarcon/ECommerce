using ECommerce.Module.Core;
using ECommerce.Module.Products.Data;
using ECommerce.Module.Products.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Module.Products
{
    public class ProductsPlugin : IPlugin
    {
        public string Name => "Products Module";

        public void ConfigureServices(IServiceCollection services, IConfiguration config)
        {
            // Agrega servicios específicos del módulo
            services.AddControllers();

            services.AddDbContext<ProductsDbContext>(options =>
                options.UseNpgsql(
                    config.GetConnectionString("DefaultConnection"),
                    x => x.MigrationsAssembly("ECommerce.Module.Products")
                ));

            services.AddScoped<IProductService, ProductService>();

        }

        public void Configure(WebApplication app)
        {
            Console.WriteLine("ProductsPlugin -> Configure ejecutado!");
            // Mapea un endpoint de prueba
            app.MapGet("/productos/test", () => "Módulo Productos funcionando correctamente");
        }

        public void MapEndpoints(WebApplication app)
        {
            app.MapGet("/productos/test2", () => "Endpoint desde MapEndpoints");
        }
    }
}
