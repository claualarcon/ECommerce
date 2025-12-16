using System.Reflection;
using ECommerce.Module.Core;
using ECommerce.Host.Extensions; // <-- Importante

var builder = WebApplication.CreateBuilder(args);

// Detectar todos los módulos automáticamente
var pluginAssemblyPaths = Directory
    .GetFiles(AppContext.BaseDirectory, "ECommerce.Module.*.dll", SearchOption.AllDirectories);

var pluginAssemblies = pluginAssemblyPaths
    .Select(Assembly.LoadFrom)
    .ToList();


Console.WriteLine("ARCHIVOS DETECTADOS:");

// Ejecutar ConfigureServices() de cada plugin
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var type in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(type)!;
        plugin.ConfigureServices(builder.Services, builder.Configuration);
    }
}

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
//servicio de imagen
app.UseStaticFiles();

// Ejecutar Configure() de cada plugin
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var type in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(type)!;
        plugin.Configure(app);
    }
}

// Ejecutar MapEndpoints() de cada plugin
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var type in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(type)!;
        plugin.MapEndpoints(app);
    }
}
app.UseCors("AllowFrontend");
app.MapControllers();


// -----------------------------------------------------------
// AUTO-MIGRACIONES DE TODOS LOS DB CONTEXT REGISTRADOS
// -----------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var provider = scope.ServiceProvider;

    provider.ApplyAllMigrations(builder.Services);
}

// -----------------------------------------------------------

app.Run();