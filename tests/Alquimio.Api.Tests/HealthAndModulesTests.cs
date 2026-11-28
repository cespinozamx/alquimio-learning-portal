using System.Net;
using Alquimio.Api.Tests.Infrastructure;

namespace Alquimio.Api.Tests;

// ST-1.09 / doc 16 §4: liveness and readiness probes; module endpoints under /api/v1/{module}.
public sealed class HealthAndModulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory(DisplayName = "ST-1.09 health probes answer when dependencies are up")]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task ST_1_09_health_probes_answer_ok(string path)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "ST-1.09 a registered module serves its endpoints under /api/v1/{module}")]
    public async Task ST_1_09_module_endpoints_are_mapped_under_versioned_group()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/v1/test/ping", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}

public sealed class ModuleValidationTests(InvalidModuleApiFactory factory) : IClassFixture<InvalidModuleApiFactory>
{
    [Fact(DisplayName = "ST-1.09 a module name that is not kebab-case stops the host at startup")]
    public void ST_1_09_invalid_module_name_fails_startup()
    {
        var exception = Should.Throw<InvalidOperationException>(() => factory.CreateClient());

        exception.Message.ShouldContain("kebab-case");
    }
}

public sealed class ReadinessTests(UnhealthyApiFactory factory) : IClassFixture<UnhealthyApiFactory>
{
    [Fact(DisplayName = "ST-1.09 readiness fails when a dependency is down, liveness does not")]
    public async Task ST_1_09_readiness_fails_when_dependency_is_down()
    {
        using var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;

        using var ready = await client.GetAsync("/health/ready", cancellationToken);
        using var live = await client.GetAsync("/health/live", cancellationToken);

        ready.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        live.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
