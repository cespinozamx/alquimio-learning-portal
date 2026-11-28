using Alquimio.BuildingBlocks.Messaging;

namespace Alquimio.BuildingBlocks.Tests;

// ST-1.13 / ADR-016: a typed handler receives the deserialized event; the event type name comes from the event.
public sealed class MessageHandlerTests
{
    [Fact(DisplayName = "ST-1.13 a typed handler receives the event it subscribes to")]
    public async Task ST_1_13_typed_handler_deserializes_payload()
    {
        var handler = new RecordingHandler();
        var id = Guid.NewGuid();
        var envelope = new MessageEnvelope(
            Guid.NewGuid(), SampleEvent.EventType, EventJson.Serialize(new SampleEvent(id, 3)), DateTimeOffset.UnixEpoch);

        await handler.HandleAsync(envelope, TestContext.Current.CancellationToken);

        handler.EventType.ShouldBe("test.sample");
        handler.Received.ShouldBe(new SampleEvent(id, 3));
        handler.Envelope.ShouldBe(envelope);
    }

    [Fact(DisplayName = "ST-1.13 events serialize with camelCase names")]
    public void ST_1_13_events_serialize_camel_case() =>
        EventJson.Serialize(new SampleEvent(Guid.Empty, 1)).ShouldBe("""{"userId":"00000000-0000-0000-0000-000000000000","count":1}""");

    [Fact(DisplayName = "ST-1.13 a payload that is not the event fails the handler")]
    public async Task ST_1_13_invalid_payload_fails()
    {
        var envelope = new MessageEnvelope(Guid.NewGuid(), SampleEvent.EventType, "null", DateTimeOffset.UnixEpoch);

        await Should.ThrowAsync<InvalidOperationException>(
            () => new RecordingHandler().HandleAsync(envelope, TestContext.Current.CancellationToken));
    }

    private sealed record SampleEvent(Guid UserId, int Count) : IDomainEvent
    {
        public static string EventType => "test.sample";
    }

    private sealed class RecordingHandler : MessageHandler<SampleEvent>
    {
        public override string Name => "test.recording";

        public SampleEvent? Received { get; private set; }

        public MessageEnvelope? Envelope { get; private set; }

        protected override Task HandleAsync(SampleEvent domainEvent, MessageEnvelope envelope, CancellationToken cancellationToken)
        {
            Received = domainEvent;
            Envelope = envelope;
            return Task.CompletedTask;
        }
    }
}
