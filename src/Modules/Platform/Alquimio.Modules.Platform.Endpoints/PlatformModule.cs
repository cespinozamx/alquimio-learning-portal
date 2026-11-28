using Alquimio.BuildingBlocks.Persistence;
using Alquimio.BuildingBlocks.Web.Modules;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.Modules.Platform.Endpoints;

/// <summary>Platform module (audit, outbox, feature flags): composition root and future endpoints under <c>/api/v1/platform</c>.</summary>
public sealed class PlatformModule : IModule
{
    public string Name => "platform";

    public void AddServices(IServiceCollection services, IConfiguration configuration) =>
        services.AddModuleDbContext<PlatformDbContext>(configuration, PlatformDbContext.Schema);

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        // No endpoints yet. The audit viewer (FR-PLT-05, `GET /api/v1/admin/audit`) needs the PlatformAdmin + MFA policy (ST-1.17).
    }
}
