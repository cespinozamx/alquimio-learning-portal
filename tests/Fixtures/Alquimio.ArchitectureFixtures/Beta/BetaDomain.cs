// ST-1.10 fixture: Domain depending on ASP.NET Core (forbidden).
using Microsoft.AspNetCore.Http;

namespace Alquimio.Modules.Beta.Domain;

public sealed class ViolatesPureDomain
{
    public HttpContext? Context { get; init; }
}
