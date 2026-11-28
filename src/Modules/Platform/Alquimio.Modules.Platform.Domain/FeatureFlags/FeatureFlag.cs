namespace Alquimio.Modules.Platform.Domain.FeatureFlags;

/// <summary>A runtime switch with optional targeting rules (roles / environments) as JSON.</summary>
public sealed class FeatureFlag
{
    public const int KeyMaxLength = 64;

    private FeatureFlag()
    {
    }

    /// <summary>Stable key, e.g. <c>labs.in-browser</c>.</summary>
    public string FlagKey { get; private set; } = string.Empty;

    public bool Enabled { get; private set; }

    public string? RulesJson { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static FeatureFlag Define(string flagKey, bool enabled, string? rulesJson, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flagKey);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(flagKey.Length, KeyMaxLength);

        return new FeatureFlag { FlagKey = flagKey, Enabled = enabled, RulesJson = rulesJson, UpdatedAt = now };
    }
}
