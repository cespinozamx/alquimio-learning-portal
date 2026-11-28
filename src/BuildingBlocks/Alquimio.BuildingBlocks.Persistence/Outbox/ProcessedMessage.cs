namespace Alquimio.BuildingBlocks.Persistence.Outbox;

/// <summary>Records that a handler already processed a message, so at-least-once delivery stays idempotent (ADR-016).</summary>
public sealed class ProcessedMessage
{
    public const int HandlerMaxLength = 256;

    private ProcessedMessage()
    {
    }

    public Guid MessageId { get; private set; }

    /// <summary>Handler name (stable, not the CLR type name, so renames do not reprocess messages).</summary>
    public string Handler { get; private set; } = string.Empty;

    public DateTimeOffset ProcessedAt { get; private set; }

    public static ProcessedMessage Create(Guid messageId, string handler, DateTimeOffset processedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(handler);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(handler.Length, HandlerMaxLength);

        return new ProcessedMessage { MessageId = messageId, Handler = handler, ProcessedAt = processedAt };
    }
}
