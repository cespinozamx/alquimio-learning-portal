using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.BuildingBlocks.Web.Modules;

/// <summary>
/// A bounded context plugged into the API host (ADR-001). Each module registers its own services and maps its
/// endpoints under <c>/api/v1/{Name}</c>; the host knows modules only through this contract.
/// </summary>
public interface IModule
{
    /// <summary>Kebab-case route segment and OpenAPI tag, e.g. <c>iam</c>.</summary>
    string Name { get; }

    void AddServices(IServiceCollection services, IConfiguration configuration);

    /// <param name="endpoints">Route group already scoped to <c>/api/v1/{Name}</c>.</param>
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
