using System.Diagnostics.Metrics;
using Alquimio.BuildingBlocks.Messaging;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.IntegrationTests.Infrastructure;
using Alquimio.Modules.Iam.Domain.Users;
using Alquimio.Modules.Platform.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alquimio.IntegrationTests;

// ST-1.13 / ADR-016: events are stored with the business change, dispatched at least once to idempotent handlers,
// retried with back-off and dead-lettered with an alert signal after 10 attempts.
public sealed class OutboxTests(MigratedDatabase database) : IClassFixture<MigratedDatabase>
{
    // Messages left by other tests in the shared database are retried too (nothing is dropped); a large batch keeps
    // them from crowding out the messages under test.
    private static readonly OutboxDispatcherOptions TestOptions = new() { BatchSize = 1000 };

    [Fact(DisplayName = "ST-1.13 an event is stored in the same transaction as the business change")]
    public async Task ST_1_13_event_is_saved_with_the_change()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var profile = NewProfile();
        var messageId = Guid.NewGuid();

        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(profile);
            context.AddOutboxMessage(new ProbeEvent(profile.Id), messageId, ManualClock.Start);
            await context.SaveChangesAsync(cancellationToken);
        }

        var stored = await StateOf(messageId);
        stored.Type.ShouldBe(ProbeEvent.Type);
        stored.PayloadJson.ShouldBe($$"""{"userId":"{{profile.Id}}"}""");
        stored.NextAttemptAt.ShouldBe(ManualClock.Start);
    }

    [Fact(DisplayName = "ST-1.13 if the business change fails, its event is not stored")]
    public async Task ST_1_13_event_rolls_back_with_the_change()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var existing = NewProfile();
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(existing);
            await context.SaveChangesAsync(cancellationToken);
        }

        var messageId = Guid.NewGuid();
        var duplicate = UserProfile.Provision(Guid.NewGuid(), existing.ExternalSubject, null, null, SupportedLocales.Default, ManualClock.Start);
        await using (var context = database.CreateIam())
        {
            context.UserProfiles.Add(duplicate);
            context.AddOutboxMessage(new ProbeEvent(duplicate.Id), messageId, ManualClock.Start);
            await Should.ThrowAsync<DbUpdateException>(() => context.SaveChangesAsync(cancellationToken));
        }

        await using var reader = database.CreatePlatform();
        (await reader.OutboxMessages.AnyAsync(m => m.Id == messageId, cancellationToken)).ShouldBeFalse();
    }

    [Fact(DisplayName = "ST-1.13 under retry, each handler runs once per message")]
    public async Task ST_1_13_handler_runs_once_per_message_under_retry()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var steady = new CountingHandler("test.steady", eventType: eventType);
        var flaky = new CountingHandler("test.flaky", failures: 1, eventType: eventType);

        await DispatchAsync(clock, steady, flaky);
        var afterFailure = await StateOf(messageId);
        (afterFailure.Attempts, afterFailure.ProcessedAt, afterFailure.DeadLettered).ShouldBe((1, null, false));
        (steady.Calls, flaky.Calls).ShouldBe((1, 1));

        clock.Advance(OutboxRetryPolicy.DelayAfter(1));
        await DispatchAsync(clock, steady, flaky);
        await DispatchAsync(clock, steady, flaky);

        (steady.Calls, flaky.Calls).ShouldBe((1, 2));
        (await StateOf(messageId)).ProcessedAt.ShouldBe(clock.GetUtcNow());
        await using var reader = database.CreatePlatform();
        (await reader.ProcessedMessages.Where(p => p.MessageId == messageId).Select(p => p.Handler).OrderBy(h => h)
            .ToListAsync(TestContext.Current.CancellationToken)).ShouldBe(["test.flaky", "test.steady"]);
    }

    [Fact(DisplayName = "ST-1.13 after 10 failed attempts the message is dead-lettered and raises an alert")]
    public async Task ST_1_13_dead_letter_raises_alert()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var doomed = new CountingHandler("test.doomed", failures: int.MaxValue, eventType: eventType);
        var logger = new ListLogger<OutboxDispatcher>();
        using var alerts = new DeadLetterCounter(eventType);

        for (var attempt = 1; attempt <= OutboxRetryPolicy.MaxAttempts; attempt++)
        {
            await DispatchAsync(clock, logger, doomed);
            clock.Advance(TimeSpan.FromHours(2));
        }

        await DispatchAsync(clock, logger, doomed);

        doomed.Calls.ShouldBe(OutboxRetryPolicy.MaxAttempts);
        var stored = await StateOf(messageId);
        stored.DeadLettered.ShouldBeTrue();
        stored.Attempts.ShouldBe(OutboxRetryPolicy.MaxAttempts);
        // Handler name and exception type only: exception messages may carry personal data (ADR-019).
        stored.LastError.ShouldBe("test.doomed: System.InvalidOperationException");
        alerts.Total.ShouldBe(1);
        logger.Entries.ShouldContain(e => e.Level == LogLevel.Error && e.Message.Contains(messageId.ToString(), StringComparison.Ordinal));
        logger.Entries.ShouldNotContain(e => e.Message.Contains(CountingHandler.SecretDetail, StringComparison.Ordinal));
    }

    [Fact(DisplayName = "ST-1.13 a message without subscribers is retried, never dropped")]
    public async Task ST_1_13_message_without_handlers_is_retried()
    {
        var clock = new ManualClock();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), UniqueType());

        await DispatchAsync(clock);

        var stored = await StateOf(messageId);
        stored.ProcessedAt.ShouldBeNull();
        stored.Attempts.ShouldBe(1);
        stored.LastError.ShouldBe($"{InProcessEventBus.NoSubscriber}: System.InvalidOperationException");
    }

    [Fact(DisplayName = "ST-1.13 a dispatcher whose lease ended does not overwrite the new owner's state")]
    public async Task ST_1_13_lost_lease_is_fenced()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var options = TestOptions;
        IReadOnlyList<Guid> stolen = [];
        // While the handler runs, the lease ends and another dispatcher claims the message.
        var slow = new CountingHandler("test.slow", eventType: eventType, onCall: async _ =>
        {
            clock.Advance(options.Lease + TimeSpan.FromSeconds(1));
            await using var other = database.CreatePlatform();
            stolen = await OutboxClaims.ClaimDueAsync(other, clock.GetUtcNow(), options.Lease, 1000, CancellationToken.None);
        });
        var logger = new ListLogger<OutboxDispatcher>();

        await DispatchAsync(clock, logger, slow);

        stolen.ShouldContain(messageId);
        var stored = await StateOf(messageId);
        stored.ProcessedAt.ShouldBeNull();
        stored.NextAttemptAt.ShouldBe(clock.GetUtcNow() + options.Lease);
        logger.Entries.ShouldContain(e => e.Message.Contains("lease ended", StringComparison.Ordinal));
    }

    [Fact(DisplayName = "ST-1.13 a message whose lease ended before its turn is left to the next claim")]
    public async Task ST_1_13_expired_lease_message_is_skipped()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var first = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var second = await EnqueueAsync(clock.GetUtcNow().AddMilliseconds(1), eventType);
        clock.Advance(TimeSpan.FromMilliseconds(1));
        var options = TestOptions;
        var slow = new CountingHandler("test.slow", eventType: eventType,
            onCall: _ => { clock.Advance(options.Lease + TimeSpan.FromSeconds(1)); return Task.CompletedTask; });

        await DispatchAsync(clock, slow);

        slow.Calls.ShouldBe(1);
        var states = new[] { await StateOf(first), await StateOf(second) };
        states.Count(m => m.ProcessedAt is null && m.Attempts == 0).ShouldBe(1);
    }

    [Fact(DisplayName = "ST-1.13 a handler already recorded by another dispatcher counts as done")]
    public async Task ST_1_13_duplicate_processed_record_is_success()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var racing = new CountingHandler("test.racing", eventType: eventType, onCall: async envelope =>
        {
            await using var other = database.CreatePlatform();
            other.ProcessedMessages.Add(ProcessedMessage.Create(envelope.MessageId, "test.racing", clock.GetUtcNow()));
            await other.SaveChangesAsync(CancellationToken.None);
        });

        await DispatchAsync(clock, racing);

        (await StateOf(messageId)).ProcessedAt.ShouldNotBeNull();
    }

    [Fact(DisplayName = "ST-1.13 changes left by a failed handler are not saved")]
    public async Task ST_1_13_failed_handler_changes_are_discarded()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var flagKey = $"probe-{Guid.NewGuid():N}";
        await EnqueueAsync(clock.GetUtcNow(), eventType);
        await using var context = database.CreatePlatform();
        var broken = new CountingHandler("test.a-broken", failures: 1, eventType: eventType, onCall: _ =>
        {
            context.FeatureFlags.Add(Modules.Platform.Domain.FeatureFlags.FeatureFlag.Define(flagKey, true, null, clock.GetUtcNow()));
            return Task.CompletedTask;
        });
        var healthy = new CountingHandler("test.b-healthy", eventType: eventType);

        var bus = new InProcessEventBus(context, [broken, healthy], clock);
        await new OutboxDispatcher(context, bus, clock, new ListLogger<OutboxDispatcher>(), TestOptions)
            .DispatchDueAsync(TestContext.Current.CancellationToken);

        healthy.Calls.ShouldBe(1);
        await using var reader = database.CreatePlatform();
        (await reader.FeatureFlags.AnyAsync(f => f.FlagKey == flagKey, TestContext.Current.CancellationToken)).ShouldBeFalse();
    }

    [Fact(DisplayName = "ST-1.13 concurrent dispatchers never claim the same message")]
    public async Task ST_1_13_concurrent_claims_are_disjoint()
    {
        var clock = new ManualClock();
        var mine = new HashSet<Guid>();
        for (var i = 0; i < 30; i++)
        {
            mine.Add(await EnqueueAsync(clock.GetUtcNow()));
        }

        var claims = await Task.WhenAll(Enumerable.Range(0, 3).Select(async _ =>
        {
            await using var context = database.CreatePlatform();
            return await OutboxClaims.ClaimDueAsync(
                context, clock.GetUtcNow(), TimeSpan.FromMinutes(5), batchSize: 15, TestContext.Current.CancellationToken);
        }));

        var claimedMine = claims.SelectMany(ids => ids).Where(mine.Contains).ToList();
        claimedMine.Count.ShouldBe(claimedMine.Distinct().Count());

        // Messages left by other tests may fill some batches; whatever was not claimed is still due, none is lost.
        await using var last = database.CreatePlatform();
        var rest = await OutboxClaims.ClaimDueAsync(
            last, clock.GetUtcNow(), TimeSpan.FromMinutes(5), batchSize: 1000, TestContext.Current.CancellationToken);
        claimedMine.Concat(rest.Where(mine.Contains)).Order().ShouldBe(mine.Order());
    }

    [Fact(DisplayName = "ST-1.13 a claimed message that was never finished is retried after its lease")]
    public async Task ST_1_13_expired_lease_releases_message()
    {
        var clock = new ManualClock();
        var messageId = await EnqueueAsync(clock.GetUtcNow());
        var lease = TimeSpan.FromMinutes(5);
        var cancellationToken = TestContext.Current.CancellationToken;

        await using var context = database.CreatePlatform();
        (await OutboxClaims.ClaimDueAsync(context, clock.GetUtcNow(), lease, 1000, cancellationToken)).ShouldContain(messageId);
        clock.Advance(TimeSpan.FromMinutes(1));
        (await OutboxClaims.ClaimDueAsync(context, clock.GetUtcNow(), lease, 1000, cancellationToken)).ShouldNotContain(messageId);
        clock.Advance(lease);
        (await OutboxClaims.ClaimDueAsync(context, clock.GetUtcNow(), lease, 1000, cancellationToken)).ShouldContain(messageId);
    }

    [Fact(DisplayName = "ST-1.13 the dispatcher works with the application role's grants")]
    public async Task ST_1_13_dispatch_as_app_role()
    {
        var clock = new ManualClock();
        var eventType = UniqueType();
        var messageId = await EnqueueAsync(clock.GetUtcNow(), eventType);
        var handler = new CountingHandler("test.app-role", eventType: eventType);

        await using (var context = await database.CreatePlatformAsAppAsync())
        {
            var bus = new InProcessEventBus(context, [handler], clock);
            await new OutboxDispatcher(context, bus, clock, new ListLogger<OutboxDispatcher>(), TestOptions)
                .DispatchDueAsync(TestContext.Current.CancellationToken);
        }

        handler.Calls.ShouldBe(1);
        (await StateOf(messageId)).ProcessedAt.ShouldNotBeNull();
    }

    private Task DispatchAsync(ManualClock clock, params IMessageHandler[] handlers) =>
        DispatchAsync(clock, new ListLogger<OutboxDispatcher>(), handlers);

    private async Task DispatchAsync(ManualClock clock, ILogger<OutboxDispatcher> logger, params IMessageHandler[] handlers)
    {
        await using var context = database.CreatePlatform();
        var bus = new InProcessEventBus(context, handlers, clock);
        await new OutboxDispatcher(context, bus, clock, logger, TestOptions)
            .DispatchDueAsync(TestContext.Current.CancellationToken);
    }

    private async Task<Guid> EnqueueAsync(DateTimeOffset now, string eventType = ProbeEvent.Type)
    {
        var id = Guid.NewGuid();
        await using var context = database.CreatePlatform();
        context.OutboxMessages.Add(OutboxMessage.Create(id, eventType, $$"""{"userId":"{{Guid.NewGuid()}}"}""", now));
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return id;
    }

    private async Task<OutboxMessage> StateOf(Guid messageId)
    {
        await using var reader = database.CreatePlatform();
        return await reader.OutboxMessages.AsNoTracking().SingleAsync(m => m.Id == messageId, TestContext.Current.CancellationToken);
    }

    // Tests share one database: each dispatch test subscribes to its own event type, so messages left by other tests
    // never reach its handlers.
    private static string UniqueType() => $"test.{Guid.NewGuid():N}";

    private static UserProfile NewProfile() =>
        UserProfile.Provision(Guid.NewGuid(), $"auth0|{Guid.NewGuid():N}", null, null, SupportedLocales.Default, ManualClock.Start);

    private sealed record ProbeEvent(Guid UserId) : IDomainEvent
    {
        public const string Type = "test.probe";

        public static string EventType => Type;
    }

    /// <summary>Counts calls; fails the first <c>failures</c> calls with a message that must never reach logs or the table.</summary>
    private sealed class CountingHandler(
        string name, int failures = 0, string eventType = ProbeEvent.Type, Func<MessageEnvelope, Task>? onCall = null) : IMessageHandler
    {
        public const string SecretDetail = "ana@example.com";

        public string Name => name;

        public string EventType => eventType;

        public int Calls { get; private set; }

        public async Task HandleAsync(MessageEnvelope envelope, CancellationToken cancellationToken)
        {
            Calls++;
            if (onCall is not null)
            {
                await onCall(envelope);
            }

            if (Calls <= failures)
            {
                throw new InvalidOperationException($"Could not notify {SecretDetail}");
            }
        }
    }

    /// <summary>Sums the dead-letter alert counter for one event type (other tests use other types).</summary>
    private sealed class DeadLetterCounter : IDisposable
    {
        private readonly MeterListener _listener = new();
        private long _total;

        public DeadLetterCounter(string eventType)
        {
            _listener.InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == OutboxMetrics.MeterName && instrument.Name == OutboxMetrics.DeadLetteredInstrument)
                {
                    listener.EnableMeasurementEvents(instrument);
                }
            };
            _listener.SetMeasurementEventCallback<long>((_, value, tags, _) =>
            {
                foreach (var tag in tags)
                {
                    if (tag is { Key: OutboxMetrics.EventTypeTag, Value: string type } && type == eventType)
                    {
                        Interlocked.Add(ref _total, value);
                    }
                }
            });
            _listener.Start();
        }

        public long Total => Interlocked.Read(ref _total);

        public void Dispose() => _listener.Dispose();
    }
}
