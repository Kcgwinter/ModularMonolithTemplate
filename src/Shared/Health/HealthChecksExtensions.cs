using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Health;

public class HealthChecksExtensions : IModule
{
    public void AddModule(IServiceCollection services, IConfiguration configuration)
    { 
        //Register for example modules DBContext, handlers, validators
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("api/v1/");
        group.Map("/healthz", () => " Shared Healthy");
    }
}