// Alquimio Learning Platform - background worker host (ADR-016, ST-1.13).
using Alquimio.BuildingBlocks.Diagnostics;
using Alquimio.BuildingBlocks.Persistence;
using Alquimio.Modules.Platform.Infrastructure.Messaging;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Alquimio.Worker;

/// <summary>
/// Entry point of the worker container: the outbox dispatcher loop plus <c>/health/live</c> and <c>/health/ready</c>.
/// Module handlers are added here explicitly with <c>AddMessageHandler</c> as modules publish events (no assembly scanning).
/// Not a static class so integration tests can use it as the <c>WebApplicationFactory</c> entry point.
/// </summary>
public sealed class WorkerHost
{
    private WorkerHost()
    {
    }

    public static void Main(string[] args) => Build(args).Run();

    public static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton(TimeProvider.System);
        // Platform schema: the outbox tables and the `sql-platform` readiness check (ST-1.11).
        builder.Services.AddModuleDbContext<PlatformDbContext>(builder.Configuration, PlatformDbContext.Schema);
        builder.Services.AddOutboxDispatcher();
        builder.Services.AddHostedService<OutboxDispatcherService>();

        var app = builder.Build();

        // Probes from the Container Apps platform only (the worker has no ingress for users); overall status only.
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains(HealthCheckTags.Ready) });

        return app;
    }
}
