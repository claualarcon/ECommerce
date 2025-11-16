using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Host.Extensions
{
    public static class DatabaseMigrationExtensions
    {
        public static void ApplyAllMigrations(this IServiceProvider serviceProvider, IServiceCollection services)
        {
            // Buscar todos los servicios que sean DbContext registrados en DI
            var dbContextDescriptors = services
                .Where(s => typeof(DbContext).IsAssignableFrom(s.ServiceType))
                .ToList();

            foreach (var descriptor in dbContextDescriptors)
            {
                using var scope = serviceProvider.CreateScope();

                var context = (DbContext)scope.ServiceProvider.GetRequiredService(descriptor.ServiceType);

                context.Database.Migrate();
            }
        }
    }
}
