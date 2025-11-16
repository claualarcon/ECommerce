using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;

namespace ECommerce.Module.Core
{
    public interface IPlugin
    {

        string Name { get; }
        void ConfigureServices(IServiceCollection services);
        void Configure(WebApplication app);
        void MapEndpoints(WebApplication app);
    }
}
