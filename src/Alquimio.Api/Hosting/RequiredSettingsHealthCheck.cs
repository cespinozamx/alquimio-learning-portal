using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Alquimio.Api.Hosting;

/// <summary>
/// Key Vault readiness (A-21): Container Apps injects Key Vault references as settings, so the revision is ready only
/// when every required secret-backed setting is present. Names come from <c>Readiness:RequiredSettings</c>; each module
/// adds its own when it starts consuming a secret (A-25). Neither names nor values are reported.
/// </summary>
internal sealed class RequiredSettingsHealthCheck(IConfiguration configuration) : IHealthCheck
{
    public const string Name = "required-settings";
    public const string SectionName = "Readiness:RequiredSettings";

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var required = configuration.GetSection(SectionName).Get<string[]>() ?? [];
        var missing = required.Count(name => string.IsNullOrWhiteSpace(configuration[name]));

        return Task.FromResult(missing == 0
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy($"{missing} required setting(s) missing."));
    }
}
