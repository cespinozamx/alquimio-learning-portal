// ST-1.11 fixture: the persistence building block may use EF Core only, and inner module layers may not use it.
using Microsoft.AspNetCore.Http;

namespace Alquimio.BuildingBlocks.Persistence.FixtureLeak
{
    /// <summary>Persistence building block depending on ASP.NET Core (forbidden: EF Core only).</summary>
    public sealed class ViolatesPersistenceFrameworks
    {
        public HttpContext? Context { get; init; }
    }

    /// <summary>Stands in for a persistence helper (EF Core conventions, DbContext registration).</summary>
    public sealed class PersistenceHelper;
}

namespace Alquimio.Modules.Beta.Domain
{
    /// <summary>Domain depending on the persistence building block (it belongs in Infrastructure).</summary>
    public sealed class ViolatesDomainPersistence
    {
        public Alquimio.BuildingBlocks.Persistence.FixtureLeak.PersistenceHelper? Helper { get; init; }
    }
}
