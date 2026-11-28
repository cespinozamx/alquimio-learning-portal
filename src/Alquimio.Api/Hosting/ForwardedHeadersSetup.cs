using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace Alquimio.Api.Hosting;

/// <summary>
/// Trusts <c>X-Forwarded-For</c> only from configured proxies (the BFF / ingress), so per-IP rate limits see the real
/// client address and cannot be spoofed by other callers. Configure <c>ForwardedHeaders:KnownNetworks</c> (CIDR list)
/// and/or <c>ForwardedHeaders:KnownProxies</c> (IP list) per environment; loopback is trusted by default.
/// </summary>
internal static class ForwardedHeadersSetup
{
    public const string SectionName = "ForwardedHeaders";

    public static IServiceCollection AddApiForwardedHeaders(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        var networks = section.GetSection("KnownNetworks").Get<string[]>() ?? [];
        var proxies = section.GetSection("KnownProxies").Get<string[]>() ?? [];

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
            // Only the closest trusted hop is honoured.
            options.ForwardLimit = 1;
            foreach (var network in networks)
            {
                options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
            }

            foreach (var proxy in proxies)
            {
                options.KnownProxies.Add(IPAddress.Parse(proxy));
            }
        });

        return services;
    }
}
