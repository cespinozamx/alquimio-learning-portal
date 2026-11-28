using System.Net.Http.Headers;
using System.Text.Json;

namespace Alquimio.Api.Tests.Infrastructure;

internal static class ProblemResponse
{
    public static HttpRequestMessage Get(string path, string? acceptLanguage = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (acceptLanguage is not null)
        {
            request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(acceptLanguage));
        }

        return request;
    }

    /// <summary>Asserts an RFC 9457 body and returns its root element.</summary>
    public static async Task<JsonElement> ReadProblemAsync(HttpResponseMessage response)
    {
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement.Clone();
        root.GetProperty("status").GetInt32().ShouldBe((int)response.StatusCode);
        root.GetProperty("traceId").GetString().ShouldNotBeNullOrWhiteSpace();
        return root;
    }
}
