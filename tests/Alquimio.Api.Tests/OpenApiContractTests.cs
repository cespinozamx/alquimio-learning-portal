using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Alquimio.Api.Tests.Infrastructure;

namespace Alquimio.Api.Tests;

// ST-1.09 / doc 16 §1: OpenAPI 3.1 generated from code; the committed snapshot feeds the generated TS client
// (packages/api-client). Set ALQUIMIO_UPDATE_OPENAPI=1 to refresh the snapshot after an intended API change.
public sealed class OpenApiContractTests(DevelopmentApiFactory factory) : IClassFixture<DevelopmentApiFactory>
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    [Fact(DisplayName = "ST-1.09 the API publishes an OpenAPI 3.1 document")]
    public async Task ST_1_09_openapi_document_is_version_3_1()
    {
        var document = await GetDocumentAsync();

        document["openapi"]!.GetValue<string>().ShouldStartWith("3.1");
    }

    [Fact(DisplayName = "ST-1.09 the OpenAPI document matches the committed contract snapshot")]
    public async Task ST_1_09_openapi_document_matches_snapshot()
    {
        var document = await GetDocumentAsync();
        var snapshotPath = Path.Combine(RepositoryPaths.Root(), "packages", "api-client", "openapi", "v1.json");
        var cancellationToken = TestContext.Current.CancellationToken;

        if (Environment.GetEnvironmentVariable("ALQUIMIO_UPDATE_OPENAPI") == "1")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(snapshotPath)!);
            var text = document.ToJsonString(Indented).ReplaceLineEndings("\n") + "\n";
            await File.WriteAllTextAsync(snapshotPath, text, new UTF8Encoding(false), cancellationToken);
        }

        File.Exists(snapshotPath).ShouldBeTrue($"Missing {snapshotPath}; run the tests with ALQUIMIO_UPDATE_OPENAPI=1.");
        var snapshot = JsonNode.Parse(await File.ReadAllTextAsync(snapshotPath, cancellationToken));
        JsonNode.DeepEquals(document, snapshot).ShouldBeTrue(
            "The API contract changed. Review the change, then refresh the snapshot with ALQUIMIO_UPDATE_OPENAPI=1.");
    }

    private async Task<JsonNode> GetDocumentAsync()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))!;
    }
}

public sealed class OpenApiExposureTests(PlainApiFactory factory) : IClassFixture<PlainApiFactory>
{
    [Fact(DisplayName = "ST-1.09 production does not serve the OpenAPI document")]
    public async Task ST_1_09_production_does_not_serve_openapi()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
