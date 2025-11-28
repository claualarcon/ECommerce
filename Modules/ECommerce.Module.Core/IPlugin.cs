using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Module.Core
{
    public interface IPlugin
    {

        string Name { get; }
        void ConfigureServices(IServiceCollection services, IConfiguration configuration);
        void Configure(WebApplication app);
        void MapEndpoints(WebApplication app);
    }
}
