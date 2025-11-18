using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Host.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyAllMigrations(this IServiceProvider provider)
        {
            // Obtener todos los DbContext registrados
            var dbContexts = provider
                .GetServices<DbContext>();

            foreach (var dbContext in dbContexts)
            {
                dbContext.Database.Migrate();
            }
        }
    }
}
