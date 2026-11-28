using System.Diagnostics;
using System.Text.Json;
using Alquimio.BuildingBlocks.Persistence.Auditing;
using Alquimio.IntegrationTests.Infrastructure;
using Alquimio.Modules.Iam.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.IntegrationTests;

// ST-1.12 / NFR-AUD-01, ADR-019, T-07: the audit log is append-only for the application, and a module writes the audit
// event in the same transaction as the change it records.
public sealed class AuditTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    private const int PermissionDenied = 229;
    private const int CreateTableDenied = 262;
    private const int NoPermissionOnObject = 1088;
    private const int DropDenied = 3701;
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    private const string InsertAuditEvent = """
        INSERT INTO platform.AuditEvent (OccurredAt, ActorId, Action, TargetType, TargetId)
        VALUES (SYSDATETIMEOFFSET(), NULL, 'test.probe', 'Probe', 'p-1')
        """;

    [Fact(DisplayName = "ST-1.12 the application role can insert and read audit events")]
    public async Task ST_1_12_app_role_can_insert_and_read_audit_events()
    {
        (await database.ErrorNumberAsAppAsync(InsertAuditEvent)).ShouldBe(0);
        (await database.ErrorNumberAsAppAsync("SELECT COUNT(*) FROM platform.AuditEvent")).ShouldBe(0);
    }

    [Theory(DisplayName = "ST-1.12 the application role cannot alter audit rows")]
    [InlineData("UPDATE platform.AuditEvent SET Action = 'tampered'")]
    [InlineData("DELETE FROM platform.AuditEvent")]
    [InlineData("MERGE platform.AuditEvent AS t USING (SELECT 1 AS x) AS s ON 1 = 1 WHEN MATCHED THEN DELETE")]
    public async Task ST_1_12_app_role_cannot_update_or_delete_audit_rows(string tampering)
    {
        await database.ExecuteAsync(InsertAuditEvent);

        (await database.ErrorNumberAsAppAsync(tampering)).ShouldBe(PermissionDenied);
        (await database.QueryStringsAsync("SELECT COUNT(*) FROM platform.AuditEvent WHERE Action = 'tampered'")).ShouldBe(["0"]);
    }

    // 1088 and 3701 mean "does not exist or you do not have permission"; the other tests prove these objects exist.
    [Fact(DisplayName = "ST-1.12 the application role cannot empty the audit table")]
    public async Task ST_1_12_app_role_cannot_truncate_audit_table() =>
        (await database.ErrorNumberAsAppAsync("TRUNCATE TABLE platform.AuditEvent")).ShouldBe(NoPermissionOnObject);

    [Theory(DisplayName = "ST-1.12 the application role reads and writes the other module tables")]
    [InlineData("UPDATE iam.UserProfile SET UpdatedAt = UpdatedAt WHERE 1 = 0")]
    [InlineData("DELETE FROM iam.RoleAssignment WHERE 1 = 0")]
    [InlineData("SELECT COUNT(*) FROM iam.Consent")]
    [InlineData("UPDATE platform.OutboxMessage SET Attempts = Attempts WHERE 1 = 0")]
    [InlineData("DELETE FROM platform.FeatureFlag WHERE 1 = 0")]
    public async Task ST_1_12_app_role_uses_module_tables(string statement) =>
        (await database.ErrorNumberAsAppAsync(statement)).ShouldBe(0);

    [Theory(DisplayName = "ST-1.12 the application role cannot change the schema or the migration history")]
    [InlineData("INSERT INTO iam.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES ('x', 'x')", PermissionDenied)]
    [InlineData("DELETE FROM platform.__EFMigrationsHistory", PermissionDenied)]
    [InlineData("CREATE TABLE iam.Probe (Id int)", CreateTableDenied)]
    [InlineData("ALTER TABLE platform.AuditEvent ADD Probe int NULL", NoPermissionOnObject)]
    [InlineData("DROP TABLE platform.FeatureFlag", DropDenied)]
    public async Task ST_1_12_app_role_has_no_ddl_or_history_rights(string statement, int expectedError) =>
        (await database.ErrorNumberAsAppAsync(statement)).ShouldBe(expectedError);

    [Fact(DisplayName = "ST-1.12 a module records the audit event in the same transaction as its change")]
    public async Task ST_1_12_audit_event_is_saved_with_the_change()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var actorId = Guid.NewGuid();
        var profile = NewProfile();
        using var activity = new Activity("ST-1.12").SetIdFormat(ActivityIdFormat.W3C).Start();

        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(profile);
            context.AddAuditEvent(
                new AuditChange("iam.role.assigned", "UserProfile", profile.Id.ToString(), actorId,
                    Before: null, After: new Dictionary<string, string?> { ["role"] = "Author" }),
                Now);
            await context.SaveChangesAsync(cancellationToken);
        }

        await using var reader = database.CreatePlatform();
        var stored = await reader.AuditEvents.SingleAsync(e => e.TargetId == profile.Id.ToString(), cancellationToken);
        stored.Action.ShouldBe("iam.role.assigned");
        stored.ActorId.ShouldBe(actorId);
        stored.OccurredAt.ShouldBe(Now);
        stored.BeforeJson.ShouldBeNull();
        JsonSerializer.Deserialize<Dictionary<string, string>>(stored.AfterJson!)
            .ShouldBe(new Dictionary<string, string> { ["role"] = "Author" });
        stored.CorrelationId.ShouldBe(activity.TraceId.ToHexString());
    }

    [Fact(DisplayName = "ST-1.12 if the audit event cannot be stored, the change is not stored either")]
    public async Task ST_1_12_change_rolls_back_without_its_audit_event()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var profile = NewProfile();
        // A probe constraint makes the database reject this one audit insert, inside the same SaveChanges as the profile.
        await database.ExecuteAsync("ALTER TABLE platform.AuditEvent ADD CONSTRAINT CK_Probe_Reject CHECK ([Action] <> 'test.reject')");

        try
        {
            await using (var context = database.CreateIam())
            {
                context.UserProfiles.Add(profile);
                context.AddAuditEvent(new AuditChange("test.reject", "UserProfile", profile.Id.ToString(), null), Now);
                await Should.ThrowAsync<DbUpdateException>(() => context.SaveChangesAsync(cancellationToken));
            }

            await using var reader = database.CreateIam();
            (await reader.UserProfiles.AnyAsync(u => u.Id == profile.Id, cancellationToken)).ShouldBeFalse();
        }
        finally
        {
            await database.ExecuteAsync("ALTER TABLE platform.AuditEvent DROP CONSTRAINT CK_Probe_Reject");
        }
    }

    // The two rollback tests fail a different statement each, so one of them fails the statement EF sends second,
    // whatever order EF chooses.
    [Fact(DisplayName = "ST-1.12 if the change cannot be stored, its audit event is not stored either")]
    public async Task ST_1_12_audit_event_rolls_back_with_its_change()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var existing = NewProfile();
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(existing);
            await context.SaveChangesAsync(cancellationToken);
        }

        // Same external subject: the unique index rejects the profile insert.
        var duplicate = UserProfile.Provision(Guid.NewGuid(), existing.ExternalSubject, null, null, SupportedLocales.Default, Now);
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(duplicate);
            context.AddAuditEvent(new AuditChange("iam.user.provisioned", "UserProfile", duplicate.Id.ToString(), null), Now);
            await Should.ThrowAsync<DbUpdateException>(() => context.SaveChangesAsync(cancellationToken));
        }

        await using var reader = database.CreatePlatform();
        (await reader.AuditEvents.AnyAsync(e => e.TargetId == duplicate.Id.ToString(), cancellationToken)).ShouldBeFalse();
    }

    [Fact(DisplayName = "ST-1.12 EF Core stores several audit events in one save under the application role")]
    public async Task ST_1_12_ef_writes_audit_events_as_app_role()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var targetId = Guid.NewGuid().ToString();
        await using var context = await database.CreatePlatformAsAppAsync();
        var first = context.AddAuditEvent(new AuditChange("test.batch", "Probe", targetId, null), Now);
        var second = context.AddAuditEvent(new AuditChange("test.batch", "Probe", targetId, null), Now);
        var third = context.AddAuditEvent(new AuditChange("test.batch", "Probe", targetId, null), Now);

        await context.SaveChangesAsync(cancellationToken);

        new[] { first.Id, second.Id, third.Id }.ShouldAllBe(id => id > 0);
        (await context.AuditEvents.CountAsync(e => e.TargetId == targetId, cancellationToken)).ShouldBe(3);
    }

    [Fact(DisplayName = "ST-1.12 Iam maps the audit table exactly as Platform, which owns its migration")]
    public void ST_1_12_shared_audit_mapping_does_not_drift()
    {
        using var iam = database.CreateIam();
        using var platform = database.CreatePlatform();

        Columns(iam).ShouldBe(Columns(platform));

        static IEnumerable<string> Columns(DbContext context)
        {
            var entity = context.Model.FindEntityType(typeof(AuditEvent))!;
            var table = Microsoft.EntityFrameworkCore.Metadata.StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema());
            return entity.GetProperties()
                .Select(p => $"{entity.GetSchema()}.{entity.GetTableName()}.{p.GetColumnName(table)} {p.GetColumnType(table)} {p.IsColumnNullable(table)}")
                .Order(StringComparer.Ordinal);
        }
    }

    [Theory(DisplayName = "ST-1.12 audit values that look like personal data are rejected (ADR-019)")]
    [InlineData("ana@example.com")]
    [InlineData("A value far longer than any code, identifier or flag that the audit trail is supposed to hold here")]
    public void ST_1_12_audit_rejects_personal_looking_values(string value)
    {
        using var context = database.CreatePlatform();
        var values = new Dictionary<string, string?> { ["displayName"] = value };

        Should.Throw<ArgumentException>(() =>
            context.AddAuditEvent(new AuditChange("iam.profile.updated", "UserProfile", "u-1", null, After: values), Now));
        Should.Throw<ArgumentException>(() =>
            context.AddAuditEvent(new AuditChange("iam.profile.updated", "UserProfile", value, null), Now));
    }

    [Fact(DisplayName = "ST-1.12 an audit event records no trace id outside a W3C trace")]
    public void ST_1_12_no_correlation_without_trace()
    {
        using var context = database.CreatePlatform();
        Activity.Current = null;

        var recorded = context.AddAuditEvent(new AuditChange("test.untraced", "Probe", "p-2", null), Now);

        recorded.CorrelationId.ShouldBeNull();
    }

    private static UserProfile NewProfile() =>
        UserProfile.Provision(Guid.NewGuid(), $"auth0|{Guid.NewGuid():N}", null, null, SupportedLocales.Default, Now);
}
