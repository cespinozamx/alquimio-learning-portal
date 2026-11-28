// ST-1.10 fixture: layer and allowlist violations inside the Beta module.
using Alquimio.Modules.Beta.Endpoints;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Alquimio.Modules.Beta.Application
{
    /// <summary>Application using a framework outside its allowlist (dependency injection).</summary>
    public sealed class ViolatesApplicationAllowlist
    {
        public IServiceCollection? Services { get; init; }
    }

    /// <summary>Application logging through the abstractions: allowed (D-24), opaque IDs only (ADR-019).</summary>
    public sealed class AllowedApplicationLogging
    {
        public ILogger<AllowedApplicationLogging>? Logger { get; init; }
    }

    /// <summary>Application using System.Net.Http (I/O belongs in Infrastructure).</summary>
    public sealed class ViolatesApplicationIo
    {
        public System.Net.Http.HttpClient? Client { get; init; }
    }
}

namespace Alquimio.Modules.Beta.Domain
{
    /// <summary>Domain stays free of logging: D-24 opens it to the Application layer only.</summary>
    public sealed class ViolatesDomainLogging
    {
        public ILogger? Logger { get; init; }
    }
}

namespace Alquimio.Modules.Beta.Infrastructure
{
    /// <summary>Infrastructure depending on its own Endpoints layer.</summary>
    public sealed class ViolatesInfrastructureToEndpoints
    {
        public BetaEndpoint? Endpoint { get; init; }
    }
}

namespace Alquimio.Modules.Beta.Endpoints
{
    public sealed class BetaEndpoint;
}

namespace Alquimio.Modules.Beta
{
    /// <summary>A module type outside any layer namespace.</summary>
    public sealed class ViolatesLayerNamespace;
}
