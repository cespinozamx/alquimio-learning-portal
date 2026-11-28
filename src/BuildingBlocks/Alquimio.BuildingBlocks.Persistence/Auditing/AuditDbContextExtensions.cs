using System.Diagnostics;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.BuildingBlocks.Persistence.Auditing;

/// <summary>Stages an audit event in a module context, so the next <c>SaveChanges</c> stores it with the change (ST-1.12).</summary>
public static class AuditDbContextExtensions
{
    /// <summary>Longest before/after value or target id: codes, flags and opaque ids fit; names and free text do not.</summary>
    public const int MaxValueLength = 64;

    /// <summary>
    /// Adds the audit event for <paramref name="change"/> to <paramref name="context"/>, which must map the audit table
    /// (<see cref="AuditModelBuilderExtensions.AddAuditTable"/>). The correlation id is the current W3C trace id, if any.
    /// ADR-019 guard: a target id, key or value that contains <c>@</c> or is longer than <see cref="MaxValueLength"/> is
    /// rejected, so an email, a name or free text cannot reach the append-only log by mistake.
    /// </summary>
    /// <exception cref="ArgumentException">A target id, key or value looks like personal data.</exception>
    public static AuditEvent AddAuditEvent(this DbContext context, AuditChange change, DateTimeOffset occurredAt)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(change);
        EnsureNotPersonal(change.TargetId, nameof(change.TargetId));
        EnsureNotPersonal(change.Before);
        EnsureNotPersonal(change.After);

        var auditEvent = AuditEvent.Record(
            occurredAt, change.ActorId, change.Action, change.TargetType, change.TargetId,
            ToJson(change.Before), ToJson(change.After), CurrentTraceId());
        context.Set<AuditEvent>().Add(auditEvent);
        return auditEvent;
    }

    private static void EnsureNotPersonal(IReadOnlyDictionary<string, string?>? values)
    {
        foreach (var (key, value) in values ?? new Dictionary<string, string?>())
        {
            EnsureNotPersonal(key, "key");
            EnsureNotPersonal(value, key);
        }
    }

    private static void EnsureNotPersonal(string? value, string name)
    {
        if (value is not null && (value.Length > MaxValueLength || value.Contains('@', StringComparison.Ordinal)))
        {
            // The value itself is never echoed: it may be the personal data being rejected.
            throw new ArgumentException($"Audit {name} must be an opaque id, code or flag (ADR-019).", nameof(value));
        }
    }

    private static string? ToJson(IReadOnlyDictionary<string, string?>? values) =>
        values is null ? null : JsonSerializer.Serialize(values);

    private static string? CurrentTraceId() =>
        Activity.Current is { IdFormat: ActivityIdFormat.W3C } activity ? activity.TraceId.ToHexString() : null;
}
