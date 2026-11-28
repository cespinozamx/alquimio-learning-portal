namespace Alquimio.BuildingBlocks.Persistence.Outbox;

/// <summary>
/// A domain event waiting for dispatch (ADR-016), written in the same transaction as the business change. The table is
/// <c>platform.OutboxMessage</c>; dispatch state (attempts, back-off, dead-letter) is managed by the worker in ST-1.13.
/// </summary>
public sealed class OutboxMessage
{
    public const int TypeMaxLength = 256;
    public const int LastErrorMaxLength = 2000;

    private OutboxMessage()
    {
    }

    public Guid Id { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>Event type name, e.g. <c>iam.user.provisioned</c>.</summary>
    public string Type { get; private set; } = string.Empty;

    /// <summary>Serialized event (opaque IDs only, ADR-019).</summary>
    public string PayloadJson { get; private set; } = string.Empty;

    public DateTimeOffset? ProcessedAt { get; private set; }

    public int Attempts { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public string? LastError { get; private set; }

    public bool DeadLettered { get; private set; }

    public static OutboxMessage Create(Guid id, string type, string payloadJson, DateTimeOffset occurredAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(payloadJson);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(type.Length, TypeMaxLength);

        return new OutboxMessage
        {
            Id = id,
            Type = type,
            PayloadJson = payloadJson,
            OccurredAt = occurredAt,
            NextAttemptAt = occurredAt,
        };
    }

    /// <summary>Every subscriber succeeded: the message is done.</summary>
    public void MarkProcessed(DateTimeOffset now)
    {
        EnsurePending();
        ProcessedAt = now;
    }

    /// <summary>
    /// Records a failed attempt and schedules the next one with <see cref="OutboxRetryPolicy"/>; after
    /// <see cref="OutboxRetryPolicy.MaxAttempts"/> failures the message is dead-lettered.
    /// </summary>
    /// <param name="error">Handler name and exception type only, never the exception message (ADR-019).</param>
    /// <returns><see langword="true"/> when this failure dead-lettered the message.</returns>
    public bool RecordFailure(string error, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        EnsurePending();

        Attempts++;
        LastError = error.Length > LastErrorMaxLength ? error[..LastErrorMaxLength] : error;
        DeadLettered = Attempts >= OutboxRetryPolicy.MaxAttempts;
        NextAttemptAt = now + OutboxRetryPolicy.DelayAfter(Attempts);
        return DeadLettered;
    }

    private void EnsurePending()
    {
        if (ProcessedAt is not null || DeadLettered)
        {
            throw new InvalidOperationException($"Outbox message {Id} is already {(DeadLettered ? "dead-lettered" : "processed")}.");
        }
    }
}
