namespace Alquimio.BuildingBlocks.Persistence.Auditing;

/// <summary>
/// An append-only audit record in <c>platform.AuditEvent</c> (NFR-AUD-01, ADR-019): opaque IDs only, never personal data.
/// The application role may only INSERT and SELECT it (T-07). Shared like the outbox, so every module context can map it
/// and audit a change in the same transaction (ST-1.12); the platform context owns its migration.
/// </summary>
public sealed class AuditEvent
{
    public const int ActionMaxLength = 64;
    public const int TargetTypeMaxLength = 64;
    public const int TargetIdMaxLength = 128;
    public const int CorrelationIdMaxLength = 64;

    private AuditEvent()
    {
    }

    /// <summary>Database identity (append-only log, doc 15 §1).</summary>
    public long Id { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    /// <summary>Acting user; <see langword="null"/> for system actions.</summary>
    public Guid? ActorId { get; private set; }

    /// <summary>Dotted action name, e.g. <c>iam.role.assigned</c>.</summary>
    public string Action { get; private set; } = string.Empty;

    public string TargetType { get; private set; } = string.Empty;

    public string TargetId { get; private set; } = string.Empty;

    public string? BeforeJson { get; private set; }

    public string? AfterJson { get; private set; }

    /// <summary>W3C trace id of the request that caused the change.</summary>
    public string? CorrelationId { get; private set; }

    public static AuditEvent Record(
        DateTimeOffset occurredAt, Guid? actorId, string action, string targetType, string targetId,
        string? beforeJson, string? afterJson, string? correlationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetType);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(action.Length, ActionMaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(targetType.Length, TargetTypeMaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(targetId.Length, TargetIdMaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(correlationId?.Length ?? 0, CorrelationIdMaxLength);

        return new AuditEvent
        {
            OccurredAt = occurredAt,
            ActorId = actorId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            BeforeJson = beforeJson,
            AfterJson = afterJson,
            CorrelationId = correlationId,
        };
    }
}
