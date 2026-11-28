using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Alquimio.BuildingBlocks.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> (R-5) build a module context without the API host: <c>migrations add</c> needs no database, and
/// <c>migrations bundle</c> / <c>database update</c> receive the real target with <c>--connection</c> at run time.
/// </summary>
public abstract class ModuleDesignTimeDbContextFactory<TContext> : IDesignTimeDbContextFactory<TContext>
    where TContext : DbContext
{
    // Placeholder only: never used to connect (no server name, no credentials).
    private const string DesignTimeConnectionString = "Server=design-time-placeholder;Database=alquimio";

    protected abstract string Schema { get; }

    public TContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TContext>();
        options.UseModuleSqlServer(DesignTimeConnectionString, Schema);
        return Create(options.Options);
    }

    protected abstract TContext Create(DbContextOptions<TContext> options);
}
