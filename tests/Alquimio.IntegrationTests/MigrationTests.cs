using Alquimio.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.IntegrationTests;

// ST-1.11 / doc 15 / doc 17: every module's migrations apply on a clean database and match the EF model.
public sealed class MigrationTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    [Fact(DisplayName = "ST-1.11 migrations create every Phase 1 table in its module schema, nothing in dbo")]
    public async Task ST_1_11_migrations_create_phase_1_tables_per_schema()
    {
        var tables = await database.QueryStringsAsync(
            "SELECT TABLE_SCHEMA + '.' + TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'");

        tables.ShouldBe(
        [
            "iam.__EFMigrationsHistory",
            "iam.Consent",
            "iam.DataSubjectRequest",
            "iam.RoleAssignment",
            "iam.UserProfile",
            "platform.__EFMigrationsHistory",
            "platform.AuditEvent",
            "platform.FeatureFlag",
            "platform.OutboxMessage",
            "platform.ProcessedMessage",
        ], ignoreOrder: true);
    }

    [Fact(DisplayName = "ST-1.11 each module model has no change missing from its migrations")]
    public void ST_1_11_models_have_no_pending_changes()
    {
        using var iam = database.CreateIam();
        using var platform = database.CreatePlatform();

        iam.Database.HasPendingModelChanges().ShouldBeFalse("Run `dotnet ef migrations add` for the iam module.");
        platform.Database.HasPendingModelChanges().ShouldBeFalse("Run `dotnet ef migrations add` for the platform module.");
    }

    [Fact(DisplayName = "ST-1.11 applying the migrations again changes nothing (idempotent migration job)")]
    public async Task ST_1_11_migrations_are_idempotent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var iam = database.CreateIam();
        await using var platform = database.CreatePlatform();

        await iam.Database.MigrateAsync(cancellationToken);
        await platform.Database.MigrateAsync(cancellationToken);

        (await iam.Database.GetPendingMigrationsAsync(cancellationToken)).ShouldBeEmpty();
        (await platform.Database.GetPendingMigrationsAsync(cancellationToken)).ShouldBeEmpty();
        (await iam.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldNotBeEmpty();
        (await platform.Database.GetAppliedMigrationsAsync(cancellationToken)).ShouldNotBeEmpty();
    }

    [Fact(DisplayName = "ST-1.11 no foreign key crosses module schemas (modules stay extractable)")]
    public async Task ST_1_11_no_cross_schema_foreign_keys()
    {
        var crossSchema = await database.QueryStringsAsync("""
            SELECT fk.name FROM sys.foreign_keys fk
            JOIN sys.tables parent ON parent.object_id = fk.parent_object_id
            JOIN sys.tables referenced ON referenced.object_id = fk.referenced_object_id
            WHERE parent.schema_id <> referenced.schema_id
            """);

        crossSchema.ShouldBeEmpty();
    }

    [Fact(DisplayName = "ST-1.11 times are datetimeoffset(3) and the profile has a rowversion")]
    public async Task ST_1_11_column_conventions()
    {
        var timeColumns = await database.QueryStringsAsync("""
            SELECT DISTINCT CAST(DATETIME_PRECISION AS varchar(2)) FROM INFORMATION_SCHEMA.COLUMNS
            WHERE DATA_TYPE = 'datetimeoffset' AND TABLE_NAME <> '__EFMigrationsHistory'
            """);
        var version = await database.QueryStringsAsync("""
            SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'iam' AND TABLE_NAME = 'UserProfile' AND COLUMN_NAME = 'Version'
            """);

        timeColumns.ShouldBe(["3"]);
        version.ShouldBe(["timestamp"]);
    }
}
