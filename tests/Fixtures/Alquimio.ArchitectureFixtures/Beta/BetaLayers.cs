// ST-1.10 fixture: layer and allowlist violations inside the Beta module.
using Alquimio.Modules.Beta.Endpoints;
using Microsoft.Extensions.Logging;

namespace Alquimio.Modules.Beta.Application
{
    /// <summary>Application using a framework outside its allowlist (logging).</summary>
    public sealed class ViolatesApplicationAllowlist
    {
        public ILogger? Logger { get; init; }
    }

    /// <summary>Application using System.Net.Http (I/O belongs in Infrastructure).</summary>
    public sealed class ViolatesApplicationIo
    {
        public System.Net.Http.HttpClient? Client { get; init; }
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
