using System.Buffers.Binary;
using System.Data.SqlTypes;
using Alquimio.BuildingBlocks.Identifiers;

namespace Alquimio.BuildingBlocks.Tests.Identifiers;

// ST-1.11 / D-20 (a) / doc 15 §1: keys follow SQL Server's uniqueidentifier sort order, so inserts are sequential.
// SqlGuid compares exactly as SQL Server does (bytes 10-15 first), so it is the oracle here; the real database
// confirms the same order in the integration tests.
public sealed class SqlServerOrderedIdGeneratorTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 11, 28, 12, 30, 45, 123, TimeSpan.Zero);

    [Fact(DisplayName = "ST-1.11 ids created later sort later in SQL Server")]
    public void ST_1_11_ids_follow_sql_server_sort_order()
    {
        var clock = new SteppingTimeProvider(FixedNow);
        var generator = new SqlServerOrderedIdGenerator(clock);

        var ids = Enumerable.Range(0, 500).Select(_ => generator.NewId()).ToList();

        var sorted = ids.OrderBy(id => new SqlGuid(id)).ToList();
        sorted.ShouldBe(ids);
    }

    [Fact(DisplayName = "ST-1.11 the creation millisecond sits in the bytes SQL Server compares first")]
    public void ST_1_11_timestamp_is_in_the_most_significant_sql_server_bytes()
    {
        var generator = new SqlServerOrderedIdGenerator(new FixedTimeProvider(FixedNow));

        var bytes = generator.NewId().ToByteArray();

        Span<byte> timestamp = stackalloc byte[8];
        bytes.AsSpan(10, 6).CopyTo(timestamp[2..]);
        BinaryPrimitives.ReadInt64BigEndian(timestamp).ShouldBe(FixedNow.ToUnixTimeMilliseconds());
    }

    [Fact(DisplayName = "ST-1.11 ids generated at the same instant are unique")]
    public void ST_1_11_ids_are_unique()
    {
        var generator = new SqlServerOrderedIdGenerator(new FixedTimeProvider(FixedNow));

        var ids = Enumerable.Range(0, 10_000).Select(_ => generator.NewId()).ToHashSet();

        ids.Count.ShouldBe(10_000);
    }

    [Fact(DisplayName = "ST-1.11 constructor rejects a null time provider")]
    public void ST_1_11_constructor_rejects_null_time_provider() =>
        Should.Throw<ArgumentNullException>(() => new SqlServerOrderedIdGenerator(null!));

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    /// <summary>Advances one millisecond per call: ordering is guaranteed per millisecond, not within one.</summary>
    private sealed class SteppingTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset _next = start;

        public override DateTimeOffset GetUtcNow()
        {
            var now = _next;
            _next = _next.AddMilliseconds(1);
            return now;
        }
    }
}
