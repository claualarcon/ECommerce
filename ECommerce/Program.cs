using System.Reflection;
using ECommerce.Module.Core;
using Microsoft.EntityFrameworkCore;
using ECommerce.Host.Extensions;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 1. DETECTAR TODOS LOS MÓDULOS (DLL Ecommerce.Module.*.dll)
// -----------------------------------------------------------
var pluginAssemblyPaths = Directory.GetFiles(
    AppContext.BaseDirectory,
    "Ecommerce.Module.*.dll"
);

var pluginAssemblies = pluginAssemblyPaths
    .Select(Assembly.LoadFrom)
    .ToList();

// -----------------------------------------------------------
// 2. REGISTRAR SERVICIOS DE LOS PLUGINS
// -----------------------------------------------------------
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var pluginType in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
        plugin.ConfigureServices(builder.Services);
    }
}

// -----------------------------------------------------------
// 3. REGISTRAR CONTROLLERS DEL HOST + MÓDULOS
// -----------------------------------------------------------
var mvcBuilder = builder.Services.AddControllers();

foreach (var assembly in pluginAssemblies)
{
    mvcBuilder.AddApplicationPart(assembly);
}

var app = builder.Build();

// -----------------------------------------------------------
// 4. EJECUTAR Configure() DE LOS PLUGINS
// -----------------------------------------------------------
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var pluginType in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
        plugin.Configure(app);
    }
}

// -----------------------------------------------------------
// 5. EJECUTAR MapEndpoints() SOLO PARA MINIMAL APIs
// -----------------------------------------------------------
foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var pluginType in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
        plugin.MapEndpoints(app);
    }
}

// -----------------------------------------------------------
// 6. AUTO-MIGRACIONES (DESARROLLO SOLAMENTE)
// -----------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var provider = scope.ServiceProvider;

    provider.ApplyAllMigrations();
}

// -----------------------------------------------------------
// 7. MAPEAR CONTROLLERS (UNA SOLA VEZ)
// -----------------------------------------------------------
app.MapControllers();

app.Run();
