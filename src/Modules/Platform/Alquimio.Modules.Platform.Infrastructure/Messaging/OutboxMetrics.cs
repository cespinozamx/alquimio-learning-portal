using System.Diagnostics.Metrics;

namespace Alquimio.Modules.Platform.Infrastructure.Messaging;

/// <summary>
/// Outbox metrics (ADR-016, doc 17 §8). <see cref="DeadLetteredInstrument"/> is the alert signal: ST-1.27 exports the meter
/// through OpenTelemetry and the "dead-lettered outbox messages" alert fires on any increase.
/// </summary>
public static class OutboxMetrics
{
    public const string MeterName = "Alquimio.Outbox";
    public const string DeadLetteredInstrument = "alquimio.outbox.dead_lettered";
    public const string EventTypeTag = "event.type";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Counter<long> DeadLettered = Meter.CreateCounter<long>(
        DeadLetteredInstrument, unit: "{message}", description: "Outbox messages dead-lettered after the last retry.");

    public static void RecordDeadLettered(string eventType) =>
        DeadLettered.Add(1, new KeyValuePair<string, object?>(EventTypeTag, eventType));
}
