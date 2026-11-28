namespace Alquimio.BuildingBlocks.Diagnostics;

/// <summary>Tags shared by the host and the modules' health checks (doc 16 §4).</summary>
public static class HealthCheckTags
{
    /// <summary>Checks that gate traffic (<c>/health/ready</c>).</summary>
    public const string Ready = "ready";

    /// <summary>Checks that need a reachable SQL database.</summary>
    public const string Sql = "sql";
}
