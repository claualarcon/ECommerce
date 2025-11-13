using ECommerce.Module.Core;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

//------Servicios base del Host------//
// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//-----------------------------------//

// ----------------------------------------------------
// Descubrir e inicializar los módulos (plugins)
// ----------------------------------------------------
var pluginType = typeof(IPlugin);

var pluginInstances = AppDomain.CurrentDomain
    .GetAssemblies()
    .SelectMany(a =>
    {
        try
        {
            return a.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            // algunos ensamblados pueden fallar al cargar tipos
            return ex.Types.Where(t => t != null)!;
        }
    })
    .Where(t => pluginType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
    .Select(t => (IPlugin)Activator.CreateInstance(t)!)
    .ToList();

    // Ejecutar ConfigureServices de cada plugin
    foreach (var plugin in pluginInstances)
    {
        Console.WriteLine($"[Plugin] Registrando servicios: {plugin.Name}");
        plugin.ConfigureServices(builder.Services);
    }

// ----------------------------------------------------
// Construir aplicación
// ----------------------------------------------------

var app = builder.Build();

// ----------------------------------------------------
// Configuración del entorno y middleware base
// ----------------------------------------------------
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// ----------------------------------------------------
// Ejecutar Configure de cada plugin
// ----------------------------------------------------
foreach (var plugin in pluginInstances)
{
    Console.WriteLine($"[Plugin] Configurando módulo: {plugin.Name}");
    plugin.Configure(app);
}

// ----------------------------------------------------
//Ejecutar la aplicación
// ----------------------------------------------------

app.Run();
