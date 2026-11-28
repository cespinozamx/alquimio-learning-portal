using System.Net;
using Alquimio.Api.Tests.Infrastructure;

namespace Alquimio.Api.Tests;

// ST-1.09 / doc 16 §2: per-user / per-IP limits; 429 with Retry-After and a rate-limited problem.
// Each test uses its own client IP or subject, so the shared fixture's buckets never collide.
public sealed class RateLimitingTests(RateLimitedApiFactory factory) : IClassFixture<RateLimitedApiFactory>
{
    [Fact(DisplayName = "ST-1.09 anonymous caller over the limit gets 429 with Retry-After")]
    public async Task ST_1_09_over_limit_returns_429_with_retry_after()
    {
        using var client = factory.CreateClient();

        (await PingAsync(client, forwardedFor: "203.0.113.10")).ShouldBe(HttpStatusCode.OK);
        (await PingAsync(client, forwardedFor: "203.0.113.10")).ShouldBe(HttpStatusCode.OK);
        using var request = Ping(forwardedFor: "203.0.113.10");
        request.Headers.AcceptLanguage.ParseAdd("en");
        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        response.Headers.RetryAfter?.Delta.ShouldNotBeNull();
        response.Headers.RetryAfter!.Delta!.Value.ShouldBeGreaterThan(TimeSpan.Zero);
        var problem = await ProblemResponse.ReadProblemAsync(response);
        problem.GetProperty("type").GetString().ShouldBe("https://alquimio.net/problems/rate-limited");
        problem.GetProperty("title").GetString().ShouldBe("Too many requests");
    }

    [Fact(DisplayName = "ST-1.09 anonymous callers behind the trusted proxy are limited per client IP")]
    public async Task ST_1_09_anonymous_callers_are_partitioned_by_forwarded_ip()
    {
        using var client = factory.CreateClient();

        (await PingAsync(client, forwardedFor: "203.0.113.20")).ShouldBe(HttpStatusCode.OK);
        (await PingAsync(client, forwardedFor: "203.0.113.20")).ShouldBe(HttpStatusCode.OK);
        (await PingAsync(client, forwardedFor: "203.0.113.20")).ShouldBe(HttpStatusCode.TooManyRequests);

        (await PingAsync(client, forwardedFor: "203.0.113.21")).ShouldBe(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "ST-1.09 authenticated users get their own, larger limit")]
    public async Task ST_1_09_authenticated_users_are_partitioned_by_subject()
    {
        using var client = factory.CreateClient();

        for (var i = 0; i < 3; i++)
        {
            (await PingAsync(client, forwardedFor: "203.0.113.30", subject: "auth0|user-a")).ShouldBe(HttpStatusCode.OK);
        }

        (await PingAsync(client, forwardedFor: "203.0.113.30", subject: "auth0|user-a")).ShouldBe(HttpStatusCode.TooManyRequests);
        (await PingAsync(client, forwardedFor: "203.0.113.30", subject: "auth0|user-b")).ShouldBe(HttpStatusCode.OK);
    }

    [Fact(DisplayName = "ST-1.09 health probes are not rate limited")]
    public async Task ST_1_09_health_probes_are_not_rate_limited()
    {
        using var client = factory.CreateClient();

        for (var i = 0; i < 5; i++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
            request.Headers.Add("X-Forwarded-For", "203.0.113.40");
            using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
        }
    }

    private static HttpRequestMessage Ping(string forwardedFor, string? subject = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/test/ping");
        request.Headers.Add("X-Forwarded-For", forwardedFor);
        if (subject is not null)
        {
            request.Headers.Add(RateLimitedApiFactory.SubjectHeader, subject);
        }

        return request;
    }

    private static async Task<HttpStatusCode> PingAsync(HttpClient client, string forwardedFor, string? subject = null)
    {
        using var request = Ping(forwardedFor, subject);
        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        return response.StatusCode;
    }
}
