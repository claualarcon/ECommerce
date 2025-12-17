using System.Reflection;
using ECommerce.Module.Core;
using ECommerce.Host.Extensions;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Mvc;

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
    }
}

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
            )
        };
    });

builder.Services.AddAuthorization();

foreach (var assembly in pluginAssemblies)
{
    var pluginTypes = assembly.GetTypes()
        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface);

    foreach (var pluginType in pluginTypes)
    {
        var plugin = (IPlugin)Activator.CreateInstance(pluginType)!;
        plugin.ConfigureServices(builder.Services, builder.Configuration);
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

// -----------------------------------------------------------
// 4. CONFIGURACION DE CORS
// -----------------------------------------------------------

string MyCorsPolicy = "CorsPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyCorsPolicy,
        policy =>
        {
            policy
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials() // si vas a usar cookies o auth
                .SetIsOriginAllowed(origin => true); // permite cualquier dominio (ideal para desarrollo)
        });
});


var app = builder.Build();

//servicio de imagen
app.UseStaticFiles();

// -----------------------------------------------------------
// 5. EJECUTAR Configure() DE LOS PLUGINS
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
// 6. EJECUTAR MapEndpoints() SOLO PARA MINIMAL APIs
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
// 7. AUTO-MIGRACIONES (DESARROLLO SOLAMENTE)
// -----------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var provider = scope.ServiceProvider;

    provider.ApplyAllMigrations();
}


// -----------------------------------------------------------
// 8. MAPEAR CONTROLLERS (UNA SOLA VEZ)
// -----------------------------------------------------------
app.UseRouting();
app.UseCors(MyCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
