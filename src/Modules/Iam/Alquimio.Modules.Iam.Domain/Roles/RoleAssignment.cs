namespace Alquimio.Modules.Iam.Domain.Roles;

/// <summary>Staff roles (ADR-015). Learner is implicit for every active user and is never assigned.</summary>
public enum Role
{
    Author,
    Reviewer,
    ContentAdmin,
    PlatformAdmin,
}

/// <summary>A role granted to a user; revocation keeps the row (audit, erasure mapping doc 15 §4).</summary>
public sealed class RoleAssignment
{
    private RoleAssignment()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Role Role { get; private set; }

    public Guid AssignedBy { get; private set; }

    public DateTimeOffset AssignedAt { get; private set; }

    public Guid? RevokedBy { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public bool IsActive => RevokedAt is null;

    public static RoleAssignment Assign(Guid id, Guid userId, Role role, Guid assignedBy, DateTimeOffset now) =>
        new() { Id = id, UserId = userId, Role = role, AssignedBy = assignedBy, AssignedAt = now };

    public void Revoke(Guid revokedBy, DateTimeOffset now)
    {
        if (!IsActive)
        {
            return;
        }

        RevokedBy = revokedBy;
        RevokedAt = now;
    }
}
