namespace Alquimio.Modules.Iam.Domain.Users;

/// <summary>
/// A learner or staff member, provisioned on first authenticated call (ST-1.16). The account stays
/// <see cref="UserStatus.PendingAttestation"/> until the 18+ attestation is recorded (FR-IAM-08, D-28).
/// </summary>
public sealed class UserProfile
{
    public const int ExternalSubjectMaxLength = 128;
    public const int EmailMaxLength = 320;
    public const int DisplayNameMaxLength = 100;

    private UserProfile()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Identity-provider subject (Auth0 <c>sub</c>); unique.</summary>
    public string ExternalSubject { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string? DisplayName { get; private set; }

    /// <summary>One of <see cref="SupportedLocales.All"/>.</summary>
    public string PreferredLocale { get; private set; } = SupportedLocales.Default;

    public Theme Theme { get; private set; }

    public ExperienceLevel? ExperienceLevel { get; private set; }

    /// <summary>Technology taxonomy term IDs (opaque, owned by the content module).</summary>
    public IReadOnlyList<Guid> InterestIds { get; private set; } = [];

    public bool IsPublicProfile { get; private set; }

    public DateTimeOffset? AgeAttestedAt { get; private set; }

    public UserStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static UserProfile Provision(
        Guid id, string externalSubject, string? email, string? displayName, string preferredLocale, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(externalSubject);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(externalSubject.Length, ExternalSubjectMaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(email?.Length ?? 0, EmailMaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(displayName?.Length ?? 0, DisplayNameMaxLength);
        if (!SupportedLocales.IsSupported(preferredLocale))
        {
            throw new ArgumentOutOfRangeException(nameof(preferredLocale), preferredLocale, "Unsupported locale.");
        }

        return new UserProfile
        {
            Id = id,
            ExternalSubject = externalSubject,
            Email = email,
            DisplayName = displayName,
            PreferredLocale = preferredLocale,
            Theme = Theme.System,
            Status = UserStatus.PendingAttestation,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    /// <summary>Records the 18+ attestation (FR-IAM-08) and activates a pending account. Idempotent.</summary>
    public void AttestAge(DateTimeOffset now)
    {
        if (Status == UserStatus.Erased)
        {
            throw new InvalidOperationException("An erased account cannot be attested.");
        }

        if (AgeAttestedAt is not null && Status == UserStatus.Active)
        {
            return;
        }

        AgeAttestedAt ??= now;
        Status = UserStatus.Active;
        UpdatedAt = now;
    }
}
