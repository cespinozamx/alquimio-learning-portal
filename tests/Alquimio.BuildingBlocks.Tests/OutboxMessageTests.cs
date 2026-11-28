using Alquimio.BuildingBlocks.Persistence.Outbox;

namespace Alquimio.BuildingBlocks.Tests;

// ST-1.13 / ADR-016: exponential back-off, at most 10 attempts, then dead-letter.
public sealed class OutboxMessageTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact(DisplayName = "ST-1.13 a failed attempt schedules the next one with exponential back-off")]
    public void ST_1_13_failure_backs_off_exponentially()
    {
        var message = NewMessage();
        var delays = new List<TimeSpan>();

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            message.RecordFailure("handler: System.TimeoutException", Now).ShouldBeFalse();
            delays.Add(message.NextAttemptAt - Now);
        }

        delays.ShouldBe([TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(20), TimeSpan.FromSeconds(40)]);
        message.Attempts.ShouldBe(4);
        message.DeadLettered.ShouldBeFalse();
        message.LastError.ShouldBe("handler: System.TimeoutException");
    }

    [Fact(DisplayName = "ST-1.13 the back-off never exceeds one hour")]
    public void ST_1_13_back_off_is_capped() =>
        OutboxRetryPolicy.DelayAfter(30).ShouldBe(TimeSpan.FromHours(1));

    [Fact(DisplayName = "ST-1.13 the tenth failure dead-letters the message")]
    public void ST_1_13_tenth_failure_dead_letters()
    {
        var message = NewMessage();

        var deadLettered = Enumerable.Range(1, OutboxRetryPolicy.MaxAttempts)
            .Select(_ => message.RecordFailure("handler: System.InvalidOperationException", Now))
            .ToList();

        deadLettered.ShouldBe([.. Enumerable.Repeat(false, 9), true]);
        message.DeadLettered.ShouldBeTrue();
        message.Attempts.ShouldBe(10);
        message.ProcessedAt.ShouldBeNull();
        Should.Throw<InvalidOperationException>(() => message.RecordFailure("x", Now));
    }

    [Fact(DisplayName = "ST-1.13 a processed message records no further attempts")]
    public void ST_1_13_processed_message_is_final()
    {
        var processed = NewMessage();
        processed.MarkProcessed(Now);

        Should.Throw<InvalidOperationException>(() => processed.RecordFailure("x", Now));
        Should.Throw<InvalidOperationException>(() => processed.MarkProcessed(Now));
        processed.ProcessedAt.ShouldBe(Now);
    }

    [Fact(DisplayName = "ST-1.13 the stored error is truncated to the column size")]
    public void ST_1_13_error_is_truncated()
    {
        var message = NewMessage();

        message.RecordFailure(new string('x', OutboxMessage.LastErrorMaxLength + 50), Now);

        message.LastError!.Length.ShouldBe(OutboxMessage.LastErrorMaxLength);
    }

    private static OutboxMessage NewMessage() =>
        OutboxMessage.Create(Guid.NewGuid(), "test.event", """{"id":"1"}""", Now);
}
