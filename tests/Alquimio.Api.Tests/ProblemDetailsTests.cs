using System.Net;
using Alquimio.Api.Tests.Infrastructure;

namespace Alquimio.Api.Tests;

// ST-1.09 / doc 16 §2-3: errors are RFC 9457 Problem Details with a stable type and localized title/detail.
public sealed class ProblemDetailsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory(DisplayName = "ST-1.09 unknown route returns a localized not-found problem")]
    [InlineData("es-419", "Recurso no encontrado")]
    [InlineData("en", "Resource not found")]
    [InlineData(null, "Recurso no encontrado")]
    [InlineData("es-MX", "Recurso no encontrado")]
    public async Task ST_1_09_unknown_route_returns_localized_not_found_problem(string? acceptLanguage, string expectedTitle)
    {
        using var client = factory.CreateClient();

        using var response = await client.SendAsync(
            ProblemResponse.Get("/api/v1/does-not-exist", acceptLanguage), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe("https://alquimio.net/problems/not-found");
        problem.GetProperty("title").GetString().ShouldBe(expectedTitle);
        problem.GetProperty("detail").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    [Theory(DisplayName = "ST-1.09 unhandled exception returns a localized internal-error problem without leaking details")]
    [InlineData("es-419", "Error inesperado")]
    [InlineData("en", "Unexpected error")]
    public async Task ST_1_09_unhandled_exception_returns_problem_without_details(string acceptLanguage, string expectedTitle)
    {
        using var client = factory.CreateClient();

        using var response = await client.SendAsync(
            ProblemResponse.Get("/api/v1/test/boom", acceptLanguage), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe("https://alquimio.net/problems/internal-error");
        problem.GetProperty("title").GetString().ShouldBe(expectedTitle);
        problem.GetRawText().ShouldNotContain("hunter2");
        problem.GetRawText().ShouldNotContain(nameof(InvalidOperationException));
    }

    [Fact(DisplayName = "ST-1.09 an endpoint problem without a type gets a stable type but keeps its detail")]
    public async Task ST_1_09_endpoint_detail_is_preserved()
    {
        using var client = factory.CreateClient();

        using var response = await client.SendAsync(
            ProblemResponse.Get("/api/v1/test/conflict", "en"), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe("https://alquimio.net/problems/conflict");
        problem.GetProperty("title").GetString().ShouldBe("Conflict");
        problem.GetProperty("detail").GetString().ShouldBe(TestModule.CustomDetail);
    }

    [Fact(DisplayName = "ST-1.09 an endpoint problem with its own type is left untouched")]
    public async Task ST_1_09_endpoint_specific_problem_is_untouched()
    {
        using var client = factory.CreateClient();

        using var response = await client.SendAsync(
            ProblemResponse.Get("/api/v1/test/consent", "es-419"), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe(TestModule.CustomType);
        problem.GetProperty("title").GetString().ShouldBe(TestModule.CustomTitle);
        problem.GetProperty("detail").GetString().ShouldBe(TestModule.CustomDetail);
    }

    [Fact(DisplayName = "ST-1.09 a wrong HTTP method returns a localized method-not-allowed problem")]
    public async Task ST_1_09_wrong_method_returns_method_not_allowed_problem()
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/test/ping");
        request.Headers.AcceptLanguage.ParseAdd("es-419");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.MethodNotAllowed);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe("https://alquimio.net/problems/method-not-allowed");
        problem.GetProperty("title").GetString().ShouldBe("Método no permitido");
    }

    [Fact(DisplayName = "ST-1.09 every problem message exists in es-419 and en")]
    public void ST_1_09_problem_messages_have_locale_parity()
    {
        var resources = Path.Combine(RepositoryPaths.Root(), "src", "Alquimio.Api", "Resources");

        var spanish = ResxKeys(Path.Combine(resources, "ProblemMessages.resx"));
        var english = ResxKeys(Path.Combine(resources, "ProblemMessages.en.resx"));

        spanish.ShouldNotBeEmpty();
        spanish.ShouldBe(english, ignoreOrder: true);
    }

    private static List<string> ResxKeys(string path) =>
        System.Xml.Linq.XDocument.Load(path).Root!.Elements("data")
            .Select(e => e.Attribute("name")!.Value).Order(StringComparer.Ordinal).ToList();
}
