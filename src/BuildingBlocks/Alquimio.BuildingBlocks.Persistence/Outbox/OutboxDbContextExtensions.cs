using Alquimio.BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.BuildingBlocks.Persistence.Outbox;

/// <summary>Stages a domain event in a module context, so the next <c>SaveChanges</c> stores it with the change (ST-1.13).</summary>
public static class OutboxDbContextExtensions
{
    /// <summary>
    /// Adds <paramref name="domainEvent"/> to the outbox of <paramref name="context"/>, which must map the outbox tables
    /// (<see cref="OutboxModelBuilderExtensions.AddOutboxTables"/>). One <c>SaveChanges</c> stores the business change and
    /// the event in a single transaction, so no explicit transaction is needed and EF's retry strategy stays valid.
    /// </summary>
    public static OutboxMessage AddOutboxMessage<TEvent>(
        this DbContext context, TEvent domainEvent, Guid messageId, DateTimeOffset occurredAt)
        where TEvent : IDomainEvent
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(domainEvent);

        var message = OutboxMessage.Create(messageId, TEvent.EventType, EventJson.Serialize(domainEvent), occurredAt);
        context.Set<OutboxMessage>().Add(message);
        return message;
    }
}
