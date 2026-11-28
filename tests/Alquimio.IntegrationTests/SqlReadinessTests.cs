using System.Net;
using Alquimio.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Alquimio.IntegrationTests;

// ST-1.09 (SQL readiness, completed in ST-1.11) / doc 16 §4: /health/ready gates traffic on the modules' database.
public sealed class SqlReadinessTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    [Fact(DisplayName = "ST-1.11 readiness passes when the database answers")]
    public async Task ST_1_11_readiness_passes_with_reachable_database()
    {
        await using var factory = new HostWithConnection(database.ConnectionString);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "ST-1.11 readiness fails without details when the database is unreachable")]
    public async Task ST_1_11_readiness_fails_with_unreachable_database()
    {
        // Port 1 on loopback: nothing listens there, so the connection is refused quickly.
        await using var factory = new HostWithConnection(
            "Server=tcp:127.0.0.1,1;Database=alquimio;Integrated Security=false;Connect Timeout=2;TrustServerCertificate=true");
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe("Unhealthy");
    }

    private sealed class HostWithConnection(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:Alquimio", connectionString);
        }
    }
}
