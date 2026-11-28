using Alquimio.ArchitectureTests.Rules;
using Alquimio.BuildingBlocks.Web.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.ArchitectureTests;

// ST-1.10 / ADR-015: every endpoint declares a named policy or anonymous access; otherwise the build fails.
public sealed class EndpointPolicyTests
{
    [Theory(DisplayName = "ST-1.10 every registered endpoint declares a named policy or anonymous access")]
    [InlineData("Production")]
    [InlineData("Development")]
    public async Task ST_1_10_every_endpoint_declares_policy_or_anonymous(string environment)
    {
        using var factory = new HostFactory(environment);

        var endpoints = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints;

        endpoints.ShouldNotBeEmpty();
        (await EndpointPolicyRule.ViolationsAsync(endpoints, factory.Services)).ShouldBeEmpty();
    }

    [Fact(DisplayName = "ST-1.10 the endpoint rule flags undeclared, unnamed and unknown policies, and honours groups")]
    public async Task ST_1_10_endpoint_rule_detects_undeclared_endpoints()
    {
        using var factory = new HostFactory("Production", new FixtureEndpointsModule());

        var violations = await EndpointPolicyRule.ViolationsAsync(
            factory.Services.GetRequiredService<EndpointDataSource>().Endpoints, factory.Services);

        violations.ShouldBe(
        [
            "GET /api/v1/fixture/typo: policy 'Typo' is not registered",
            "GET /api/v1/fixture/undeclared: no named policy or anonymous access",
            "GET /api/v1/fixture/unnamed: no named policy or anonymous access",
        ]);
    }

    private sealed class HostFactory(string environment, IModule? extraModule = null) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(environment);
            if (extraModule is not null)
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddSingleton<IModule>(extraModule);
                    services.AddAuthorizationBuilder().AddPolicy("RequireLearner", policy => policy.RequireAuthenticatedUser());
                });
            }
        }
    }

    private sealed class FixtureEndpointsModule : IModule
    {
        public string Name => "fixture";

        public void AddServices(IServiceCollection services, IConfiguration configuration)
        {
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet("/undeclared", () => Results.Ok());
            endpoints.MapGet("/unnamed", () => Results.Ok()).RequireAuthorization();
            endpoints.MapGet("/named", () => Results.Ok()).RequireAuthorization("RequireLearner");
            endpoints.MapGet("/anonymous", () => Results.Ok()).AllowAnonymous();
            endpoints.MapGet("/typo", () => Results.Ok()).RequireAuthorization("Typo");
            // A policy on the group applies to every endpoint inside it.
            var group = endpoints.MapGroup("/grouped").RequireAuthorization("RequireLearner");
            group.MapGet("/child", () => Results.Ok());
        }
    }
}
