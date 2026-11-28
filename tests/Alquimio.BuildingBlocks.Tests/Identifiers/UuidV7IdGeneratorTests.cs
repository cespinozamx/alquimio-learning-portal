using System.Globalization;
using Alquimio.BuildingBlocks.Identifiers;

namespace Alquimio.BuildingBlocks.Tests.Identifiers;

// ST-1.02 (first sample test) / doc 15 §1: keys are UUIDv7 generated in the application.
public sealed class UuidV7IdGeneratorTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 11, 28, 12, 30, 45, 123, TimeSpan.Zero);

    [Fact(DisplayName = "ST-1.02 new id is an RFC 9562 version 7 UUID")]
    public void ST_1_02_new_id_is_uuid_version_7()
    {
        var generator = new UuidV7IdGenerator(new FixedTimeProvider(FixedNow));

        var id = generator.NewId();

        id.Version.ShouldBe(7);
        // RFC 9562 variant: the two most significant bits of octet 8 are 10.
        (id.Variant & 0b1100).ShouldBe(0b1000);
    }

    [Fact(DisplayName = "ST-1.02 new id embeds the UTC milliseconds from the time provider")]
    public void ST_1_02_new_id_embeds_time_provider_timestamp()
    {
        var generator = new UuidV7IdGenerator(new FixedTimeProvider(FixedNow));

        var id = generator.NewId();

        // The first 48 bits of a UUIDv7 are the Unix epoch in milliseconds (big-endian).
        // Guid.ToString prints RFC 9562 byte order, so the first 12 hex digits are those 48 bits.
        var embeddedMilliseconds = long.Parse(id.ToString("N")[..12], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        embeddedMilliseconds.ShouldBe(FixedNow.ToUnixTimeMilliseconds());
    }

    [Fact(DisplayName = "ST-1.02 ids generated at the same instant are unique")]
    public void ST_1_02_ids_are_unique()
    {
        var generator = new UuidV7IdGenerator(new FixedTimeProvider(FixedNow));

        var ids = Enumerable.Range(0, 1_000).Select(_ => generator.NewId()).ToHashSet();

        ids.Count.ShouldBe(1_000);
    }

    [Fact(DisplayName = "ST-1.02 constructor rejects a null time provider")]
    public void ST_1_02_constructor_rejects_null_time_provider() =>
        Should.Throw<ArgumentNullException>(() => new UuidV7IdGenerator(null!));

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
