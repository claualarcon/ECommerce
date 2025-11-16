using ECommerce.Module.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Module.Product
{
    public class ProductsPlugin : IPlugin
    {
        public string Name => "Productos";

        public void ConfigureServices(IServiceCollection services)
        {
            // Agrega servicios específicos del módulo
            services.AddControllers();
        }

        public void Configure(WebApplication app)
        {
            // Mapea un endpoint de prueba
            app.MapGet("/productos/test", () => "Módulo Productos funcionando correctamente");
        }

        public void MapEndpoints(WebApplication app)
        {
            throw new NotImplementedException();
        }
    }
}
