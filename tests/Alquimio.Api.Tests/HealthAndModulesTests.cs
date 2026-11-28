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

// A-21: Key Vault readiness = the secret-backed settings that Container Apps injects are present.
public sealed class MissingSecretReadinessTests(MissingSecretApiFactory factory) : IClassFixture<MissingSecretApiFactory>
{
    [Fact(DisplayName = "ST-1.09 readiness fails when a required secret-backed setting is missing, without naming it")]
    public async Task ST_1_09_readiness_fails_when_required_secret_is_missing()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.ShouldNotContain(MissingSecretApiFactory.MissingSetting);
        body.ShouldNotContain("accesskey");
    }
}

public sealed class PresentSecretReadinessTests(PresentSecretApiFactory factory) : IClassFixture<PresentSecretApiFactory>
{
    [Fact(DisplayName = "ST-1.09 readiness passes when every required secret-backed setting is present")]
    public async Task ST_1_09_readiness_passes_when_required_secrets_are_present()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}

// ST-1.11: SQL readiness. A missing connection string makes the revision not ready; it must not crash the probe.
public sealed class MissingDatabaseReadinessTests(MissingDatabaseApiFactory factory) : IClassFixture<MissingDatabaseApiFactory>
{
    [Fact(DisplayName = "ST-1.11 readiness answers 503 without details when the SQL connection string is missing")]
    public async Task ST_1_11_readiness_fails_when_connection_string_is_missing()
    {
        using var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;

        using var ready = await client.GetAsync("/health/ready", cancellationToken);
        using var live = await client.GetAsync("/health/live", cancellationToken);

        ready.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        live.StatusCode.ShouldBe(HttpStatusCode.OK);
        var body = await ready.Content.ReadAsStringAsync(cancellationToken);
        body.ShouldBe("Unhealthy");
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
