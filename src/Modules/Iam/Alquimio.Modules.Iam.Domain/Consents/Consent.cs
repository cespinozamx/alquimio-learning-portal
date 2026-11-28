namespace Alquimio.Modules.Iam.Domain.Consents;

public enum ConsentType
{
    Terms,
    Privacy,
    MarketingEmail,
    ReengagementEmail,
}

/// <summary>
/// An immutable consent decision for one policy version (FR-IAM-06, T-16). The current consent is the latest row per
/// user and type; history is never rewritten.
/// </summary>
public sealed class Consent
{
    public const int PolicyVersionMaxLength = 32;

    private Consent()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public ConsentType ConsentType { get; private set; }

    public string PolicyVersion { get; private set; } = string.Empty;

    public bool Granted { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }

    public static Consent Record(Guid id, Guid userId, ConsentType type, string policyVersion, bool granted, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(policyVersion);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(policyVersion.Length, PolicyVersionMaxLength);

        return new Consent
        {
            Id = id,
            UserId = userId,
            ConsentType = type,
            PolicyVersion = policyVersion,
            Granted = granted,
            RecordedAt = now,
        };
    }
}
