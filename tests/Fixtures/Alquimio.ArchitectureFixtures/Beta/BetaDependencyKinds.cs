// ST-1.10 fixture: each type reaches another module's internals through a different kind of dependency.
using Alquimio.Modules.Alpha.Domain;
using Alquimio.Modules.Alpha.Infrastructure;

namespace Alquimio.Modules.Beta.Application;

/// <summary>Generic argument.</summary>
public sealed class ViolatesViaGenericArgument
{
    public IReadOnlyList<AlphaItem> Items { get; init; } = [];
}

/// <summary>Base type.</summary>
public sealed class ViolatesViaBaseType : AlphaBase;

/// <summary>Attribute.</summary>
[AlphaMarker]
public sealed class ViolatesViaMarker;

/// <summary>Method body only (the signature is clean).</summary>
public sealed class ViolatesViaMethodBody
{
    public static Guid Create() => new AlphaItem { Id = Guid.Empty }.Id;
}

/// <summary>Application reaching another module's Infrastructure.</summary>
public sealed class ViolatesViaOtherInfrastructure
{
    public AlphaRepository? Repository { get; init; }
}
