namespace Alquimio.Modules.Iam.Domain.Users;

/// <summary>Account lifecycle (doc 15 §2, D-28). Only <see cref="Active"/> requires the 18+ attestation.</summary>
public enum UserStatus
{
    PendingAttestation,
    Active,
    Erased,
}

/// <summary>UI theme preference (FR-PLT-02).</summary>
public enum Theme
{
    System,
    Light,
    Dark,
}

/// <summary>Self-declared experience level (FR-IAM-03). Values assumed, A-37.</summary>
public enum ExperienceLevel
{
    Beginner,
    Intermediate,
    Advanced,
}
