using Alquimio.BuildingBlocks.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.BuildingBlocks.Persistence;

/// <summary>Registers a module's <see cref="DbContext"/> on the shared Azure SQL database (ADR-001, ADR-006).</summary>
public static class PersistenceServiceCollectionExtensions
{
    /// <summary>
    /// <c>ConnectionStrings:Alquimio</c>. In Azure it names the server and database and authenticates with the managed
    /// identity (<c>Authentication=Active Directory Managed Identity</c>), so it holds no secret (doc 12).
    /// </summary>
    public const string ConnectionStringName = "Alquimio";

    private static readonly TimeSpan ReadinessTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Adds <typeparamref name="TContext"/> with its own schema and migrations history table, plus a readiness check
    /// named <c>sql-{schema}</c>. The connection string is read when the context is first created, so a missing value
    /// makes readiness fail instead of crashing the host.
    /// </summary>
    public static IServiceCollection AddModuleDbContext<TContext>(
        this IServiceCollection services, IConfiguration configuration, string schema)
        where TContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);

        services.AddDbContext<TContext>(options => options.UseModuleSqlServer(RequiredConnectionString(configuration), schema));
        services.AddHealthChecks().AddCheck<DbContextReadinessCheck<TContext>>(
            $"sql-{schema}", tags: [HealthCheckTags.Ready, HealthCheckTags.Sql], timeout: ReadinessTimeout);

        return services;
    }

    /// <summary>SQL Server options every module context uses: per-schema history table and transient-fault retries.</summary>
    public static DbContextOptionsBuilder UseModuleSqlServer(this DbContextOptionsBuilder options, string connectionString, string schema)
    {
        ArgumentNullException.ThrowIfNull(options);

        return options.UseSqlServer(connectionString, sql => sql
            .MigrationsHistoryTable(HistoryRepository.DefaultTableName, schema)
            .EnableRetryOnFailure());
    }

    private static string RequiredConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        return string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.")
            : connectionString;
    }
}
