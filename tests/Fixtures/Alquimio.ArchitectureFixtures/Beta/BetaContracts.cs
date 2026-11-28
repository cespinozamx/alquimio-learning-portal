// ST-1.10 fixture: a contract exposing its own module Domain type (forbidden: contracts must stand alone).
using Alquimio.Modules.Beta.Domain;

namespace Alquimio.Modules.Beta.Contracts;

public sealed class ViolatesStandaloneContract
{
    public ViolatesPureDomain? Leaked { get; init; }
}
