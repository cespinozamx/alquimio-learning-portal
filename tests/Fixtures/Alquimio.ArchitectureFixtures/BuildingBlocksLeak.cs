// ST-1.10 fixture: framework-free BuildingBlocks depending on ASP.NET Core (forbidden).
using Microsoft.AspNetCore.Http;

namespace Alquimio.BuildingBlocks.FixtureLeak;

public sealed class ViolatesFrameworkFreeBuildingBlocks
{
    public HttpContext? Context { get; init; }
}
