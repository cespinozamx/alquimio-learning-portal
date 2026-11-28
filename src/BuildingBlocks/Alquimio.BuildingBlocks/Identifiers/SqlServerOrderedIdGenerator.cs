using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Alquimio.BuildingBlocks.Identifiers;

/// <summary>
/// Identifiers that SQL Server sorts by creation time (D-20 option a, doc 15 §1), so clustered-index inserts are
/// sequential. SQL Server compares a <c>uniqueidentifier</c> starting from bytes 10-15 of <see cref="Guid.ToByteArray()"/>;
/// those bytes hold the 48-bit Unix-millisecond timestamp (big-endian) and bytes 0-9 are random.
/// Ordering is guaranteed per millisecond only. These are <b>not</b> RFC 9562 UUIDv7 values (no version bits).
/// Time comes from <see cref="TimeProvider"/> so tests and callers control the clock.
/// </summary>
public sealed class SqlServerOrderedIdGenerator : IIdGenerator
{
    private const int RandomBytes = 10;
    private const int TimestampBytes = 6;

    private readonly TimeProvider _timeProvider;

    public SqlServerOrderedIdGenerator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _timeProvider = timeProvider;
    }

    public Guid NewId()
    {
        Span<byte> bytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(bytes[..RandomBytes]);

        Span<byte> timestamp = stackalloc byte[sizeof(long)];
        BinaryPrimitives.WriteInt64BigEndian(timestamp, _timeProvider.GetUtcNow().ToUnixTimeMilliseconds());
        timestamp[(sizeof(long) - TimestampBytes)..].CopyTo(bytes[RandomBytes..]);

        return new Guid(bytes);
    }
}
