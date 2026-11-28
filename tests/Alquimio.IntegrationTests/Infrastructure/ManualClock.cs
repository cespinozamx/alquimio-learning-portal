namespace Alquimio.IntegrationTests.Infrastructure;

/// <summary>A clock that moves only when a test advances it (ST-1.13 back-off and lease tests).</summary>
public sealed class ManualClock : TimeProvider
{
    /// <summary>A fixed start, after the dates other tests use, so the tests control which messages are due.</summary>
    public static readonly DateTimeOffset Start = new(2030, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private DateTimeOffset _now = Start;

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now = _now.Add(by);
}
