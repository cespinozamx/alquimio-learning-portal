using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.ArchitectureTests.Rules;

/// <summary>
/// ADR-015 default deny: every endpoint declares a <b>registered, named</b> policy (<c>RequireAuthorization("RequireLearner")</c>,
/// on the endpoint or its group) or anonymous access (<c>AllowAnonymous()</c>). A bare <c>RequireAuthorization()</c>
/// does not count. Middleware-only handlers (<c>app.Use</c>) are not endpoints and are out of scope.
/// </summary>
internal static class EndpointPolicyRule
{
    public static async Task<IReadOnlyList<string>> ViolationsAsync(IEnumerable<Endpoint> endpoints, IServiceProvider services)
    {
        var provider = services.GetService<IAuthorizationPolicyProvider>();
        var violations = new List<string>();

        foreach (var endpoint in endpoints)
        {
            if (endpoint is not RouteEndpoint route)
            {
                violations.Add($"{endpoint.DisplayName}: not a route endpoint, cannot be verified");
                continue;
            }

            if (route.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            {
                continue;
            }

            var policies = route.Metadata.GetOrderedMetadata<IAuthorizeData>()
                .Select(data => data.Policy)
                .OfType<string>()
                .Where(policy => policy.Length > 0)
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (policies.Count == 0)
            {
                violations.Add($"{Describe(route)}: no named policy or anonymous access");
                continue;
            }

            foreach (var policy in policies)
            {
                if (provider is null || await provider.GetPolicyAsync(policy) is null)
                {
                    violations.Add($"{Describe(route)}: policy '{policy}' is not registered");
                }
            }
        }

        return violations.Order(StringComparer.Ordinal).ToList();
    }

    private static string Describe(RouteEndpoint endpoint)
    {
        var methods = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? ["*"];
        return $"{string.Join(',', methods)} /{endpoint.RoutePattern.RawText?.TrimStart('/')}";
    }
}
