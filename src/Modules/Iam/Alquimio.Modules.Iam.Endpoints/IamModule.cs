using Alquimio.BuildingBlocks.Persistence;
using Alquimio.BuildingBlocks.Web.Modules;
using Alquimio.Modules.Iam.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.Modules.Iam.Endpoints;

/// <summary>Identity & access module (FR-IAM-*): composition root and, from ST-1.16, its endpoints under <c>/api/v1/iam</c>.</summary>
public sealed class IamModule : IModule
{
    public string Name => "iam";

    public void AddServices(IServiceCollection services, IConfiguration configuration) =>
        services.AddModuleDbContext<IamDbContext>(configuration, IamDbContext.Schema);

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        // No endpoints yet: /me and role administration arrive in ST-1.16..ST-1.21.
    }
}
