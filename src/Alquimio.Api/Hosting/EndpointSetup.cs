using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Alquimio.Api.Hosting;

/// <summary>Platform endpoints outside <c>/api/v1</c>: OpenAPI document and health probes (doc 16 §2, §4).</summary>
internal static class EndpointSetup
{
    /// <summary>Health checks that gate traffic carry this tag (DB from ST-1.11).</summary>
    public const string ReadinessTag = "ready";

    /// <summary>Health checks owned by the host: secret-backed settings (A-21). The SQL check arrives with ST-1.11.</summary>
    public static IServiceCollection AddApiHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks().AddCheck<RequiredSettingsHealthCheck>(RequiredSettingsHealthCheck.Name, tags: [ReadinessTag]);
        return services;
    }

    public static IServiceCollection AddApiOpenApi(this IServiceCollection services) =>
        services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Title = "Alquimio Platform API";
            document.Info.Version = "v1";
            // The generated client receives its base URL at runtime; keep host names out of the contract.
            document.Servers?.Clear();
            return Task.CompletedTask;
        }));

    /// <summary>
    /// The document is served in Development only, so deployed environments do not publish the API surface.
    /// The contract travels as the committed snapshot (packages/api-client/openapi/v1.json).
    /// </summary>
    public static WebApplication MapApiOpenApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        return app;
    }

    /// <summary>
    /// Anonymous and not rate limited on purpose: the API ingress is internal (ADR-014) and probes come from the
    /// platform. Responses carry only the overall status, never check names or details. ST-1.10's default-deny
    /// policy must keep these two routes explicitly anonymous.
    /// </summary>
    public static IEndpointRouteBuilder MapApiHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        // Liveness: the process answers; no dependency checks (a DB outage must not restart replicas).
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false })
            .DisableRateLimiting();
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains(ReadinessTag) })
            .DisableRateLimiting();
        return endpoints;
    }
}
