using Ecommerce.Module.User.Data;
using Ecommerce.Module.User.Interfaces;
using Ecommerce.Module.User.Services;
using Ecommerce.Module.User.Services.Security;
using ECommerce.Module.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class UserPlugin : IPlugin
{
    public string Name => "User";

    public void ConfigureServices(IServiceCollection services, IConfiguration config)
    {
        // Registrar DbContext
        services.AddDbContext<UserDbContext>(options =>
            options.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                x => x.MigrationsAssembly("Ecommerce.Module.User")
            ));

        // Registrar Services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<IProvinceService, ProvinceService>();
        services.AddScoped<IAuthService, AuthService>();
        // Registrar Security Services
        services.AddSingleton<PasswordHasher>();
        services.AddScoped<JwtService>();
    }

    public void Configure(WebApplication app)
    {
        // Middlewares propios del módulo si los necesitás
    }

    public void MapEndpoints(WebApplication app)
    {
    }
}
