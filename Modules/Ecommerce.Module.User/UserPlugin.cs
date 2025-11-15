using ECommerce.Module.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Module.User
{
    public class UserPlugin : IPlugin
    {
        public string Name => "Users";

        public void ConfigureServices(IServiceCollection services)
        {
            // Agrega servicios específicos del módulo
            services.AddControllers();
        }

        public void Configure(WebApplication app)
        {
            // Mapea un endpoint de prueba
            app.MapGet("/User/test", () => "Módulo Productos funcionando correctamente");
        }
    }
}
