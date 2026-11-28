using Alquimio.BuildingBlocks.Identifiers;
using Alquimio.BuildingBlocks.Persistence.Auditing;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.IntegrationTests.Infrastructure;
using Alquimio.Modules.Iam.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.IntegrationTests;

// ST-1.11: EF Core mappings round-trip through the real database (doc 15 §1-2, D-20, D-28).
public sealed class PersistenceTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact(DisplayName = "ST-1.11 a provisioned profile is pending until the 18+ attestation, then active")]
    public async Task ST_1_11_profile_round_trip_and_attestation()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var profile = NewProfile();
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(profile);
            await context.SaveChangesAsync(cancellationToken);
        }

        await using (var context = database.CreateIam())
        {
            var stored = await context.UserProfiles.SingleAsync(u => u.Id == profile.Id, cancellationToken);
            stored.Status.ShouldBe(UserStatus.PendingAttestation);
            stored.Theme.ShouldBe(Theme.System);
            stored.InterestIds.ShouldBeEmpty();
            stored.AttestAge(Now.AddMinutes(1));
            await context.SaveChangesAsync(cancellationToken);
        }

        await using (var context = database.CreateIam())
        {
            var stored = await context.UserProfiles.SingleAsync(u => u.Id == profile.Id, cancellationToken);
            stored.Status.ShouldBe(UserStatus.Active);
            stored.AgeAttestedAt.ShouldBe(Now.AddMinutes(1));
        }
    }

    [Fact(DisplayName = "ST-1.11 attesting a pending profile that already has an attestation date activates it")]
    public async Task ST_1_11_attestation_activates_pending_profile_with_date()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var profile = NewProfile();
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(profile);
            await context.SaveChangesAsync(cancellationToken);
        }

        await database.ExecuteAsync($"UPDATE iam.UserProfile SET AgeAttestedAt = SYSUTCDATETIME() WHERE Id = '{profile.Id}'");

        await using (var context = database.CreateIam())
        {
            var stored = await context.UserProfiles.SingleAsync(u => u.Id == profile.Id, cancellationToken);
            var attestedAt = stored.AgeAttestedAt;
            stored.AttestAge(Now.AddDays(1));
            stored.Status.ShouldBe(UserStatus.Active);
            stored.AgeAttestedAt.ShouldBe(attestedAt);
        }
    }

    [Fact(DisplayName = "ST-1.11 concurrent updates of a profile are detected (rowversion)")]
    public async Task ST_1_11_profile_optimistic_concurrency()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var profile = NewProfile();
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(profile);
            await context.SaveChangesAsync(cancellationToken);
        }

        await using var first = database.CreateIam();
        await using var second = database.CreateIam();
        var firstCopy = await first.UserProfiles.SingleAsync(u => u.Id == profile.Id, cancellationToken);
        var secondCopy = await second.UserProfiles.SingleAsync(u => u.Id == profile.Id, cancellationToken);
        firstCopy.AttestAge(Now.AddMinutes(1));
        secondCopy.AttestAge(Now.AddMinutes(2));
        await first.SaveChangesAsync(cancellationToken);

        await Should.ThrowAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync(cancellationToken));
    }

    [Fact(DisplayName = "ST-1.11 SQL Server stores generated ids in creation order (D-20)")]
    public async Task ST_1_11_generated_ids_are_sequential_in_sql_server()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var generator = new SqlServerOrderedIdGenerator(new SteppingTimeProvider(Now));
        var created = Enumerable.Range(0, 50).Select(_ => generator.NewId()).ToList();

        await using (var context = database.CreateIam())
        {
            // Insert in reverse so the order can only come from the key bytes.
            foreach (var id in Enumerable.Reverse(created))
            {
                context.UserProfiles.Add(NewProfile(id));
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        await using var reader = database.CreateIam();
        var stored = await reader.UserProfiles.Where(u => created.Contains(u.Id)).OrderBy(u => u.Id).Select(u => u.Id).ToListAsync(cancellationToken);
        stored.ShouldBe(created);
    }

    [Fact(DisplayName = "ST-1.11 outbox messages are stored pending and audit ids increase")]
    public async Task ST_1_11_platform_round_trip()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var message = OutboxMessage.Create(Guid.NewGuid(), "iam.user.provisioned", """{"userId":"00000000-0000-0000-0000-000000000001"}""", Now);
        var first = AuditEvent.Record(Now, null, "iam.role.assigned", "UserProfile", "u-1", null, """{"role":"Author"}""", null);
        var second = AuditEvent.Record(Now, null, "iam.role.revoked", "UserProfile", "u-1", """{"role":"Author"}""", null, null);

        await using (var context = database.CreatePlatform())
        {
            context.OutboxMessages.Add(message);
            context.AuditEvents.AddRange(first, second);
            await context.SaveChangesAsync(cancellationToken);
        }

        await using var reader = database.CreatePlatform();
        var pending = await reader.OutboxMessages
            .Where(m => m.ProcessedAt == null && !m.DeadLettered && m.NextAttemptAt <= Now)
            .Select(m => m.Id)
            .ToListAsync(cancellationToken);
        pending.ShouldContain(message.Id);
        second.Id.ShouldBeGreaterThan(first.Id);
    }

    private static UserProfile NewProfile(Guid? id = null) =>
        UserProfile.Provision(id ?? Guid.NewGuid(), $"auth0|{Guid.NewGuid():N}", null, null, SupportedLocales.Default, Now);

    private sealed class SteppingTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _next = start;

        public override DateTimeOffset GetUtcNow()
        {
            var now = _next;
            _next = _next.AddMilliseconds(1);
            return now;
        }
    }
}
