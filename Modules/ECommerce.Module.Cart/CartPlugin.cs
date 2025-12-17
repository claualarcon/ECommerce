using ECommerce.Module.Cart.Data;
using ECommerce.Module.Cart.Services;
using ECommerce.Module.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Module.Cart
{
    public class CartPlugin : IPlugin
    {
        public string Name => "Cart Module";

        public void ConfigureServices(IServiceCollection services, IConfiguration config)
        {
            // Agrega servicios específicos del módulo
            services.AddControllers();

            // Registrar CartDbContext
            services.AddDbContext<CartDbContext>(options =>
                options.UseNpgsql(
                    config.GetConnectionString("DefaultConnection"),
                    x => x.MigrationsAssembly("ECommerce.Module.Cart")
                ));

            // Registrar Services
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
        }

        public void Configure(WebApplication app)
        {
            Console.WriteLine("CartPlugin -> Configure ejecutado!");
        }

        public void MapEndpoints(WebApplication app)
        {
            // Endpoints adicionales si se necesitan
        }
    }
}
