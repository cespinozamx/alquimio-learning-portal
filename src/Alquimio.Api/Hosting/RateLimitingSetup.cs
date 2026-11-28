using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Alquimio.Api.Hosting;

/// <summary>Request limits from doc 16 §2. Bound from configuration section <c>RateLimiting</c>.</summary>
internal sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    public int AuthenticatedPermitsPerWindow { get; set; } = 120;

    public int AnonymousPermitsPerWindow { get; set; } = 60;

    public int SensitiveWritePermitsPerWindow { get; set; } = 10;

    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(1);
}

internal static class RateLimitingSetup
{
    /// <summary>Policy for sensitive writes (10 per minute per user/IP); endpoints opt in with RequireRateLimiting.</summary>
    public const string SensitiveWritesPolicy = "sensitive-writes";

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<RateLimitingOptions>()
            .Bind(configuration.GetSection(RateLimitingOptions.SectionName))
            .Validate(o => o.AuthenticatedPermitsPerWindow > 0 && o.AnonymousPermitsPerWindow > 0
                           && o.SensitiveWritePermitsPerWindow > 0 && o.Window > TimeSpan.Zero,
                "Rate limits and window must be positive.")
            .ValidateOnStart();

        services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = WriteRejectionAsync;
            limiter.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
            {
                var options = Options(http);
                var (key, isUser) = PartitionKey(http);
                return FixedWindow(key, isUser ? options.AuthenticatedPermitsPerWindow : options.AnonymousPermitsPerWindow, options.Window);
            });
            limiter.AddPolicy(SensitiveWritesPolicy, http =>
            {
                var options = Options(http);
                return FixedWindow(PartitionKey(http).Key, options.SensitiveWritePermitsPerWindow, options.Window);
            });
        });

        return services;
    }

    private static RateLimitingOptions Options(HttpContext http) =>
        http.RequestServices.GetRequiredService<IOptions<RateLimitingOptions>>().Value;

    /// <summary>
    /// Opaque Auth0 subject (ADR-019). ST-1.16 must keep the raw <c>sub</c> claim (JwtBearer <c>MapInboundClaims = false</c>).
    /// </summary>
    public const string SubjectClaim = "sub";

    // Per user when authenticated, otherwise per client IP (after UseForwardedHeaders).
    private static (string Key, bool IsUser) PartitionKey(HttpContext http) =>
        http.User.FindFirst(SubjectClaim)?.Value is { Length: > 0 } subject
            ? ($"user:{subject}", true)
            : ($"ip:{ClientNetwork(http.Connection.RemoteIpAddress)}", false);

    // IPv6 clients are grouped per /64 so rotating addresses inside one allocation does not reset the limit.
    private static string ClientNetwork(IPAddress? address)
    {
        if (address is null)
        {
            return "unknown";
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
        {
            return address.ToString();
        }

        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, 8, 8);
        return $"{new IPAddress(bytes)}/64";
    }

    private static RateLimitPartition<string> FixedWindow(string key, int permits, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = window,
            QueueLimit = 0,
        });

    private static async ValueTask WriteRejectionAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var http = context.HttpContext;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            var seconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
            http.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
        }

        if (http.Response.HasStarted)
        {
            return;
        }

        http.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await http.RequestServices.GetRequiredService<IProblemDetailsService>()
            .WriteAsync(new ProblemDetailsContext { HttpContext = http });
    }
}
