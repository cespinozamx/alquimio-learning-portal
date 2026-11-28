using Alquimio.IntegrationTests.Infrastructure;

namespace Alquimio.IntegrationTests;

// ST-1.11 / doc 15 §3: the database itself enforces the Phase 1 invariants (D-28 for the 18+ attestation).
public sealed class ConstraintTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    private const int CheckViolation = 547;
    private const int UniqueIndexViolation = 2601;
    private const int PrimaryKeyViolation = 2627;

    [Fact(DisplayName = "ST-1.11 the external subject is unique (JIT provisioning stays idempotent)")]
    public async Task ST_1_11_external_subject_is_unique()
    {
        await database.ExecuteAsync(InsertUser(subject: "auth0|duplicate"));

        (await database.ErrorNumberOfAsync(InsertUser(subject: "auth0|duplicate"))).ShouldBe(UniqueIndexViolation);
    }

    [Fact(DisplayName = "ST-1.11 email is unique, but many profiles may have no email (erased accounts)")]
    public async Task ST_1_11_email_is_unique_when_present()
    {
        await database.ExecuteAsync(InsertUser(email: null));
        await database.ExecuteAsync(InsertUser(email: null));
        await database.ExecuteAsync(InsertUser(email: "learner@example.test"));

        (await database.ErrorNumberOfAsync(InsertUser(email: "learner@example.test"))).ShouldBe(UniqueIndexViolation);
    }

    [Theory(DisplayName = "ST-1.11 only supported locales are accepted")]
    [InlineData("es-419", 0)]
    [InlineData("en", 0)]
    [InlineData("pt-BR", CheckViolation)]
    public async Task ST_1_11_locale_check(string locale, int expectedError) =>
        (await database.ErrorNumberOfAsync(InsertUser(locale: locale))).ShouldBe(expectedError);

    [Theory(DisplayName = "ST-1.11 an active account requires the 18+ attestation (D-28)")]
    [InlineData("PendingAttestation", false, 0)]
    [InlineData("Active", true, 0)]
    [InlineData("Active", false, CheckViolation)]
    [InlineData("Erased", false, 0)]
    [InlineData("Suspended", true, CheckViolation)]
    public async Task ST_1_11_attestation_check(string status, bool attested, int expectedError) =>
        (await database.ErrorNumberOfAsync(InsertUser(status: status, attested: attested))).ShouldBe(expectedError);

    [Theory(DisplayName = "ST-1.11 enums and JSON columns are checked")]
    [InlineData("Theme", "'Purple'")]
    [InlineData("ExperienceLevel", "'Guru'")]
    [InlineData("InterestsJson", "'not json'")]
    public async Task ST_1_11_enum_and_json_checks(string column, string value) =>
        (await database.ErrorNumberOfAsync(InsertUser(overrideColumn: column, overrideValue: value))).ShouldBe(CheckViolation);

    [Theory(DisplayName = "ST-1.11 every enum and JSON column of the other tables is checked")]
    [InlineData("iam.RoleAssignment", "CK_RoleAssignment_Role")]
    [InlineData("iam.Consent", "CK_Consent_ConsentType")]
    [InlineData("iam.DataSubjectRequest", "CK_DataSubjectRequest_RequestType")]
    [InlineData("iam.DataSubjectRequest", "CK_DataSubjectRequest_Status")]
    [InlineData("platform.OutboxMessage", "CK_OutboxMessage_PayloadJson")]
    [InlineData("platform.AuditEvent", "CK_AuditEvent_BeforeJson")]
    [InlineData("platform.AuditEvent", "CK_AuditEvent_AfterJson")]
    [InlineData("platform.FeatureFlag", "CK_FeatureFlag_RulesJson")]
    public async Task ST_1_11_check_constraints_exist(string table, string constraint) =>
        (await database.QueryStringsAsync(
            $"SELECT name FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('{table}') AND name = '{constraint}' AND is_disabled = 0"))
        .ShouldBe([constraint]);

    [Fact(DisplayName = "ST-1.11 invalid JSON is rejected in the outbox payload")]
    public async Task ST_1_11_outbox_payload_must_be_json() =>
        (await database.ErrorNumberOfAsync($"""
            INSERT INTO platform.OutboxMessage (Id, OccurredAt, Type, PayloadJson, Attempts, NextAttemptAt, DeadLettered)
            VALUES ('{Guid.NewGuid()}', SYSUTCDATETIME(), 'iam.user.provisioned', 'not json', 0, SYSUTCDATETIME(), 0)
            """)).ShouldBe(CheckViolation);

    [Fact(DisplayName = "ST-1.11 a handler processes a message at most once")]
    public async Task ST_1_11_processed_message_key()
    {
        var sql = $"INSERT INTO platform.ProcessedMessage (MessageId, Handler, ProcessedAt) VALUES ('{Guid.NewGuid()}', 'search.index', SYSUTCDATETIME())";
        await database.ExecuteAsync(sql);

        (await database.ErrorNumberOfAsync(sql)).ShouldBe(PrimaryKeyViolation);
    }

    [Fact(DisplayName = "ST-1.11 a user holds a role at most once while it is active")]
    public async Task ST_1_11_one_active_assignment_per_role()
    {
        var userId = Guid.NewGuid();
        await database.ExecuteAsync(InsertUser(id: userId));
        await database.ExecuteAsync(InsertRole(userId, revoked: true));
        await database.ExecuteAsync(InsertRole(userId, revoked: false));

        (await database.ErrorNumberOfAsync(InsertRole(userId, revoked: false))).ShouldBe(UniqueIndexViolation);
        (await database.ErrorNumberOfAsync(InsertRole(userId, revoked: true))).ShouldBe(0);
    }

    [Fact(DisplayName = "ST-1.11 child rows need an existing profile")]
    public async Task ST_1_11_role_assignment_requires_profile() =>
        (await database.ErrorNumberOfAsync(InsertRole(Guid.NewGuid(), revoked: false))).ShouldBe(CheckViolation);

    [Theory(DisplayName = "ST-1.11 doc 15 indexes exist with their key order and filters")]
    [InlineData("iam.Consent", "IX_Consent_Current", "UserId+,ConsentType+,RecordedAt-", null)]
    [InlineData("iam.DataSubjectRequest", "IX_DataSubjectRequest_Queue", "Status+,RequestedAt+", null)]
    [InlineData("platform.AuditEvent", "IX_AuditEvent_Target", "TargetType+,TargetId+,OccurredAt+", null)]
    [InlineData("platform.AuditEvent", "IX_AuditEvent_Actor", "ActorId+,OccurredAt+", null)]
    [InlineData("platform.OutboxMessage", "IX_OutboxMessage_Pending", "NextAttemptAt+", "([ProcessedAt] IS NULL AND [DeadLettered]=(0))")]
    [InlineData("iam.RoleAssignment", "UX_RoleAssignment_Active", "UserId+,Role+", "([RevokedAt] IS NULL)")]
    public async Task ST_1_11_indexes_exist(string table, string index, string keys, string? filter)
    {
        var rows = await database.QueryStringsAsync($"""
            SELECT STRING_AGG(c.name + IIF(ic.is_descending_key = 1, '-', '+'), ',') WITHIN GROUP (ORDER BY ic.key_ordinal)
                   + '|' + ISNULL(i.filter_definition, '')
            FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal > 0
            JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
            WHERE i.object_id = OBJECT_ID('{table}') AND i.name = '{index}'
            GROUP BY i.filter_definition
            """);

        rows.ShouldBe([$"{keys}|{filter}"]);
    }

    private static string InsertUser(
        Guid? id = null, string? subject = null, string? email = "", string locale = "es-419",
        string status = "PendingAttestation", bool attested = false, string? overrideColumn = null, string? overrideValue = null)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Id"] = $"'{id ?? Guid.NewGuid()}'",
            ["ExternalSubject"] = $"'{subject ?? "auth0|" + Guid.NewGuid().ToString("N")}'",
            ["Email"] = email switch { null => "NULL", "" => $"'{Guid.NewGuid():N}@example.test'", _ => $"'{email}'" },
            ["PreferredLocale"] = $"'{locale}'",
            ["Theme"] = "'System'",
            ["ExperienceLevel"] = "NULL",
            ["InterestsJson"] = "'[]'",
            ["IsPublicProfile"] = "0",
            ["AgeAttestedAt"] = attested ? "SYSUTCDATETIME()" : "NULL",
            ["Status"] = $"'{status}'",
            ["CreatedAt"] = "SYSUTCDATETIME()",
            ["UpdatedAt"] = "SYSUTCDATETIME()",
        };
        if (overrideColumn is not null)
        {
            values[overrideColumn] = overrideValue!;
        }

        return $"INSERT INTO iam.UserProfile ({string.Join(", ", values.Keys)}) VALUES ({string.Join(", ", values.Values)})";
    }

    private static string InsertRole(Guid userId, bool revoked) => $"""
        INSERT INTO iam.RoleAssignment (Id, UserId, Role, AssignedBy, AssignedAt, RevokedBy, RevokedAt)
        VALUES ('{Guid.NewGuid()}', '{userId}', 'Author', '{Guid.NewGuid()}', SYSUTCDATETIME(),
                {(revoked ? $"'{Guid.NewGuid()}', SYSUTCDATETIME()" : "NULL, NULL")})
        """;
}
