using Alquimio.BuildingBlocks.Persistence;
using Alquimio.BuildingBlocks.Persistence.Migrations;
using Alquimio.Modules.Iam.Infrastructure.Persistence;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.IntegrationTests.Infrastructure;

/// <summary>A fresh database with every module's migrations applied, as the pipeline's migration job does (doc 17).</summary>
public sealed class MigratedDatabase(SqlServerContainer server) : IAsyncLifetime
{
    /// <summary>A database user whose only membership is the application role, as the API's managed identity (ST-1.12).</summary>
    private const string AppProbeUser = "app_probe";

    public string ConnectionString { get; } = server.ConnectionStringFor($"alquimio_{Guid.NewGuid():N}");

    // Impersonated sessions are never pooled: a statement that fails before REVERT would hand them to the next test.
    private string UnpooledConnectionString => new SqlConnectionStringBuilder(ConnectionString) { Pooling = false }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await using var iam = CreateIam();
        await iam.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await using var platform = CreatePlatform();
        await platform.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await ExecuteAsync($"""
            CREATE USER [{AppProbeUser}] WITHOUT LOGIN;
            ALTER ROLE [{AppRoleMigrations.Role}] ADD MEMBER [{AppProbeUser}];
            """);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public IamDbContext CreateIam() => new(Options<IamDbContext>(IamDbContext.Schema));

    public PlatformDbContext CreatePlatform() => new(Options<PlatformDbContext>(PlatformDbContext.Schema));

    /// <summary>A platform context whose session runs as the application role (ST-1.12): EF's own SQL under app grants.</summary>
    public async Task<PlatformDbContext> CreatePlatformAsAppAsync()
    {
        var connection = new SqlConnection(UnpooledConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using (var command = new SqlCommand($"EXECUTE AS USER = N'{AppProbeUser}';", connection))
        {
            await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
        }

        var builder = new DbContextOptionsBuilder<PlatformDbContext>();
        builder.UseSqlServer(connection, contextOwnsConnection: true);
        return new PlatformDbContext(builder.Options);
    }

    public Task ExecuteAsync(string sql) => ExecuteAsync(ConnectionString, sql);

    /// <summary>Runs <paramref name="sql"/> and returns the SQL Server error number, or 0 when it succeeds.</summary>
    public Task<int> ErrorNumberOfAsync(string sql) => ErrorNumberOfAsync(ConnectionString, sql);

    /// <summary>
    /// Runs <paramref name="sql"/> as the application role (ST-1.12, T-07) and returns the SQL Server error number, or 0
    /// when it succeeds.
    /// </summary>
    public Task<int> ErrorNumberAsAppAsync(string sql) => ErrorNumberOfAsync(UnpooledConnectionString, $"""
        EXECUTE AS USER = N'{AppProbeUser}';
        {sql};
        REVERT;
        """);

    public async Task<IReadOnlyList<string>> QueryStringsAsync(string sql)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        var values = new List<string>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            values.Add(Convert.ToString(reader.GetValue(0), System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty);
        }

        return values;
    }

    private static async Task ExecuteAsync(string connectionString, string sql)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }

    private static async Task<int> ErrorNumberOfAsync(string connectionString, string sql)
    {
        try
        {
            await ExecuteAsync(connectionString, sql);
            return 0;
        }
        catch (SqlException exception)
        {
            return exception.Number;
        }
    }

    private DbContextOptions<TContext> Options<TContext>(string schema)
        where TContext : DbContext
    {
        var builder = new DbContextOptionsBuilder<TContext>();
        builder.UseModuleSqlServer(ConnectionString, schema);
        return builder.Options;
    }
}
