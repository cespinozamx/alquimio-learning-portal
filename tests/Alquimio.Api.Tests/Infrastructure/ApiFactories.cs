using System.Net;
using System.Security.Claims;
using Alquimio.BuildingBlocks.Diagnostics;
using Alquimio.BuildingBlocks.Web.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Alquimio.Api.Tests.Infrastructure;

/// <summary>
/// API host as deployed (Production settings, no test endpoints). These in-memory tests have no database, so the
/// modules' SQL readiness checks are removed here; Alquimio.IntegrationTests covers them against a real SQL Server.
/// </summary>
public class PlainApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.ConfigureTestServices(services => services.PostConfigure<HealthCheckServiceOptions>(options =>
        {
            foreach (var sql in options.Registrations.Where(r => r.Tags.Contains(HealthCheckTags.Sql)).ToList())
            {
                options.Registrations.Remove(sql);
            }
        }));
    }
}

/// <summary>API host as deployed, with its SQL readiness checks, but no <c>ConnectionStrings:Alquimio</c> configured.</summary>
public sealed class MissingDatabaseApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Production");
}

/// <summary>Development host: the only environment that serves the OpenAPI document.</summary>
public sealed class DevelopmentApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Development");
}

/// <summary>API host plus <see cref="TestModule"/>, so pipeline behaviour can be exercised through real endpoints.</summary>
public class ApiFactory : PlainApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddSingleton<IModule, TestModule>());
    }
}

/// <summary>
/// Small limits and a long window (no window roll-over during a test). Requests arrive from a trusted proxy
/// (10.1.2.3, like the BFF/ingress) and may carry <see cref="SubjectHeader"/> to simulate an authenticated user.
/// </summary>
public sealed class RateLimitedApiFactory : ApiFactory
{
    public const string SubjectHeader = "X-Test-Subject";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("RateLimiting:AnonymousPermitsPerWindow", "2");
        builder.UseSetting("RateLimiting:AuthenticatedPermitsPerWindow", "3");
        builder.UseSetting("RateLimiting:Window", "01:00:00");
        builder.UseSetting("ForwardedHeaders:KnownNetworks:0", "10.0.0.0/8");
        builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, SimulatedEdgeStartupFilter>());
    }

    // Runs before the host pipeline: sets the proxy address and, when asked, an authenticated principal
    // (stands in for JWT authentication, which ST-1.16 adds before the rate limiter).
    private sealed class SimulatedEdgeStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, nextMiddleware) =>
            {
                context.Connection.RemoteIpAddress = IPAddress.Parse("10.1.2.3");
                if (context.Request.Headers.TryGetValue(SubjectHeader, out var subject))
                {
                    context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", subject.ToString())], "Test"));
                }

                return nextMiddleware(context);
            });
            next(app);
        };
    }
}

/// <summary>A readiness dependency that is down.</summary>
public sealed class UnhealthyApiFactory : ApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services
            .AddHealthChecks()
            .AddCheck("dependency-down", () => HealthCheckResult.Unhealthy(), tags: ["ready"]));
    }
}

/// <summary>
/// Readiness requires two secret-backed settings (Key Vault references, A-21); only the first one is present.
/// </summary>
public sealed class MissingSecretApiFactory : PlainApiFactory
{
    public const string PresentSetting = "Email:ConnectionString";
    public const string MissingSetting = "Mentor:ApiKey";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Readiness:RequiredSettings:0", PresentSetting);
        builder.UseSetting("Readiness:RequiredSettings:1", MissingSetting);
        builder.UseSetting(PresentSetting, "endpoint=https://example.invalid/;accesskey=test-only");
    }
}

/// <summary>Readiness requires one secret-backed setting, and it is present.</summary>
public sealed class PresentSecretApiFactory : PlainApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Readiness:RequiredSettings:0", MissingSecretApiFactory.PresentSetting);
        builder.UseSetting(MissingSecretApiFactory.PresentSetting, "endpoint=https://example.invalid/;accesskey=test-only");
    }
}

/// <summary>A module whose name is not a kebab-case route segment.</summary>
public sealed class InvalidModuleApiFactory : PlainApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddSingleton<IModule, BadlyNamedModule>());
    }

    private sealed class BadlyNamedModule : IModule
    {
        public string Name => "Learning Paths";

        public void AddServices(IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
        }

        public void MapEndpoints(Microsoft.AspNetCore.Routing.IEndpointRouteBuilder endpoints)
        {
        }
    }
}
