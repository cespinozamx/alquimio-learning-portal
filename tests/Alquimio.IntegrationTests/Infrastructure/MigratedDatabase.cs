using Alquimio.BuildingBlocks.Persistence;
using Alquimio.Modules.Iam.Infrastructure.Persistence;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.IntegrationTests.Infrastructure;

/// <summary>A fresh database with every module's migrations applied, as the pipeline's migration job does (doc 17).</summary>
public sealed class MigratedDatabase(SqlServerContainer server) : IAsyncLifetime
{
    public string ConnectionString { get; } = server.ConnectionStringFor($"alquimio_{Guid.NewGuid():N}");

    public async ValueTask InitializeAsync()
    {
        await using var iam = CreateIam();
        await iam.Database.MigrateAsync(TestContext.Current.CancellationToken);
        await using var platform = CreatePlatform();
        await platform.Database.MigrateAsync(TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public IamDbContext CreateIam() => new(Options<IamDbContext>(IamDbContext.Schema));

    public PlatformDbContext CreatePlatform() => new(Options<PlatformDbContext>(PlatformDbContext.Schema));

    public async Task ExecuteAsync(string sql)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>Runs <paramref name="sql"/> and returns the SQL Server error number, or 0 when it succeeds.</summary>
    public async Task<int> ErrorNumberOfAsync(string sql)
    {
        try
        {
            await ExecuteAsync(sql);
            return 0;
        }
        catch (SqlException exception)
        {
            return exception.Number;
        }
    }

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

    private DbContextOptions<TContext> Options<TContext>(string schema)
        where TContext : DbContext
    {
        var builder = new DbContextOptionsBuilder<TContext>();
        builder.UseModuleSqlServer(ConnectionString, schema);
        return builder.Options;
    }
}
