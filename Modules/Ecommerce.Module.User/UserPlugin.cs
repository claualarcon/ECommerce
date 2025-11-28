//using Ecommerce.Module.User.Data;
//using ECommerce.Module.Core;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;

//public class UserPlugin : IPlugin
//{
//    public string Name => "User";

//    public void ConfigureServices(IServiceCollection services)
//    {
//        services.AddDbContext<UserDbContext>(options =>
//            options.UseNpgsql(
//                "name=DefaultConnection",
//                x => x.MigrationsAssembly("Ecommerce.Module.User")
//            ));
//    }

//    public void Configure(WebApplication app)
//    {
//        // Middlewares propios del módulo si los necesitás
//    }

//    public void MapEndpoints(WebApplication app)
//    {
//        app.MapGet("/user/test", () => "User module OK");
//    }
//}
