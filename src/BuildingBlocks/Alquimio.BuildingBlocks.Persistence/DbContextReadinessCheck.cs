using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Alquimio.BuildingBlocks.Persistence;

/// <summary>
/// SQL readiness (ST-1.09 / ST-1.11): the module's database answers. The context is resolved inside the check, so a
/// missing or malformed connection string reports Unhealthy (503) instead of failing the probe (500). Reports no
/// server, database or error details; the probe response carries only the overall status.
/// </summary>
internal sealed class DbContextReadinessCheck<TContext>(IServiceProvider services) : IHealthCheck
    where TContext : DbContext
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var dbContext = services.GetRequiredService<TContext>();
            return await dbContext.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy("Database unreachable.");
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
        {
            // Configuration problem (e.g. ConnectionStrings:Alquimio missing): not ready, without echoing the value.
            return HealthCheckResult.Unhealthy("Database not configured.");
        }
    }
}
