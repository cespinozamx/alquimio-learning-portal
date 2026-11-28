// ST-1.10 fixture: the Beta module Application layer. "Violates*" breaks one rule; "Allowed*" must pass.
using Alquimio.Modules.Alpha.Contracts;
using Alquimio.Modules.Alpha.Domain;

namespace Alquimio.Modules.Beta.Application;

/// <summary>Cross-module reference to another module's Domain: forbidden.</summary>
public sealed class ViolatesModuleBoundary
{
    public AlphaItem? Item { get; init; }
}

/// <summary>Cross-module reference through the published contract: allowed.</summary>
public sealed class AllowedContractReference
{
    public AlphaCreated? Created { get; init; }
}
