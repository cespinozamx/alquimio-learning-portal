using System.Text.Json;

namespace Alquimio.BuildingBlocks.Messaging;

/// <summary>The one JSON format of stored events (camelCase), shared by the writer and every handler.</summary>
public static class EventJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize<TEvent>(TEvent domainEvent)
        where TEvent : IDomainEvent => JsonSerializer.Serialize(domainEvent, Options);

    public static TEvent? Deserialize<TEvent>(string payloadJson)
        where TEvent : IDomainEvent => JsonSerializer.Deserialize<TEvent>(payloadJson, Options);
}
