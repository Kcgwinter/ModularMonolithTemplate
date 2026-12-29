using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared;

public interface IModule
{
    public AddModule(IServiceCollection services, IConfiguration configuration);
    public MapEndpoints(IEndpointRouteBuilder endpoints);
    

}