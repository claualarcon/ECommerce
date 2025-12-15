using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ECommerce.Host.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyAllMigrations(this IServiceProvider provider)
        {
            // Obtener todos los assemblies cargados que contienen módulos
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.FullName != null && 
                           (a.FullName.Contains("Ecommerce.Module") || 
                            a.FullName.Contains("ECommerce.Module")))
                .ToList();

            // Buscar todos los tipos que heredan de DbContext
            var dbContextTypes = new List<Type>();
            
            foreach (var assembly in assemblies)
            {
                try
                {
                    var types = assembly.GetTypes()
                        .Where(t => typeof(DbContext).IsAssignableFrom(t) && 
                                   !t.IsAbstract && 
                                   !t.IsInterface)
                        .ToList();
                    
                    dbContextTypes.AddRange(types);
                }
                catch (ReflectionTypeLoadException)
                {
                    // Ignorar errores de carga de tipos
                    Console.WriteLine($"Advertencia: No se pudieron cargar algunos tipos del assembly {assembly.FullName}");
                }
            }

            // Aplicar migraciones a cada DbContext encontrado
            foreach (var dbContextType in dbContextTypes.Distinct())
            {
                try
                {
                    // Crear un scope para cada DbContext
                    using var scope = provider.CreateScope();
                    
                    // Obtener el DbContext usando reflexión con el método genérico GetRequiredService
                    var getServiceMethod = typeof(ServiceProviderServiceExtensions)
                        .GetMethods()
                        .FirstOrDefault(m => m.Name == nameof(ServiceProviderServiceExtensions.GetRequiredService) && 
                                            m.GetParameters().Length == 1 &&
                                            m.IsGenericMethod);
                    
                    if (getServiceMethod != null)
                    {
                        var genericMethod = getServiceMethod.MakeGenericMethod(dbContextType);
                        var dbContext = genericMethod.Invoke(null, new object[] { scope.ServiceProvider }) as DbContext;
                        
                        if (dbContext != null)
                        {
                            Console.WriteLine($"Aplicando migraciones para {dbContextType.Name}...");
                            dbContext.Database.Migrate();
                            Console.WriteLine($"✓ Migraciones aplicadas correctamente para {dbContextType.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"⚠ No se pudo obtener el método GetRequiredService para {dbContextType.Name}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Error al aplicar migraciones para {dbContextType.Name}: {ex.Message}");
                    // Continuar con el siguiente DbContext en lugar de fallar completamente
                }
            }
        }
    }
}
