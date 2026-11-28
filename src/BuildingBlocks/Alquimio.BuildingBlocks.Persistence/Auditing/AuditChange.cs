namespace Alquimio.BuildingBlocks.Persistence.Auditing;

/// <summary>
/// What an audited action changed (NFR-AUD-01): who did what to which target, with the before/after values.
/// <para>
/// ADR-019: values are opaque IDs, codes and flags only (a role, a status, a locale), never an email, a name or free
/// text, so erasing a person's profile leaves the audit trail pseudonymous.
/// </para>
/// </summary>
/// <param name="Action">Dotted action name, <c>{module}.{entity}.{verb}</c>, e.g. <c>iam.role.assigned</c>.</param>
/// <param name="TargetType">Entity name of the target, e.g. <c>UserProfile</c>.</param>
/// <param name="TargetId">Opaque id of the target.</param>
/// <param name="ActorId">Acting user; <see langword="null"/> for system actions.</param>
/// <param name="Before">Changed values before the action; <see langword="null"/> when the target is new.</param>
/// <param name="After">Changed values after the action; <see langword="null"/> when the target is removed.</param>
public sealed record AuditChange(
    string Action,
    string TargetType,
    string TargetId,
    Guid? ActorId,
    IReadOnlyDictionary<string, string?>? Before = null,
    IReadOnlyDictionary<string, string?>? After = null);
