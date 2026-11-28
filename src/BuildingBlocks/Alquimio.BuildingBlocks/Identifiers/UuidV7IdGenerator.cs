namespace Alquimio.BuildingBlocks.Identifiers;

/// <summary>
/// RFC 9562 version 7 identifiers: a 48-bit Unix-millisecond timestamp followed by random bits (doc 15 §1).
/// IDs are ordered by millisecond only; ordering within the same millisecond is not guaranteed.
/// Time comes from <see cref="TimeProvider"/> so tests and callers control the clock.
/// </summary>
public sealed class UuidV7IdGenerator : IIdGenerator
{
    private readonly TimeProvider _timeProvider;

    public UuidV7IdGenerator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _timeProvider = timeProvider;
    }

    public Guid NewId() => Guid.CreateVersion7(_timeProvider.GetUtcNow());
}
