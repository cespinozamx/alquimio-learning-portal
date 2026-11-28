namespace Alquimio.BuildingBlocks.Persistence.Outbox;

/// <summary>ADR-016 retries: exponential back-off from 5 s (5, 10, 20 … s, at most 1 h), 10 attempts, then dead-letter.</summary>
public static class OutboxRetryPolicy
{
    public const int MaxAttempts = 10;

    private static readonly TimeSpan FirstDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaxDelay = TimeSpan.FromHours(1);

    /// <summary>Delay before the next attempt, after <paramref name="failedAttempts"/> failures (1 or more).</summary>
    public static TimeSpan DelayAfter(int failedAttempts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(failedAttempts, 1);

        // Past 20 doublings the cap has long applied; limiting the exponent keeps the arithmetic finite.
        var doublings = Math.Min(failedAttempts - 1, 20);
        var delay = FirstDelay * Math.Pow(2, doublings);
        return delay < MaxDelay ? delay : MaxDelay;
    }
}
