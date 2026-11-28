using Alquimio.BuildingBlocks.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Alquimio.Modules.Platform.Infrastructure.Messaging;

/// <summary>Registration of the outbox dispatcher (worker host) and of module message handlers (ST-1.13).</summary>
public static class MessagingServiceCollectionExtensions
{
    /// <summary>Dispatcher and in-process bus, scoped per dispatch round. Needs the platform DbContext and a TimeProvider.</summary>
    public static IServiceCollection AddOutboxDispatcher(this IServiceCollection services, OutboxDispatcherOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton(options ?? new OutboxDispatcherOptions());
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddScoped<OutboxDispatcher>();
        return services;
    }

    /// <summary>Subscribes <typeparamref name="THandler"/>; it is resolved per dispatch round, like a request.</summary>
    public static IServiceCollection AddMessageHandler<THandler>(this IServiceCollection services)
        where THandler : class, IMessageHandler
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<IMessageHandler, THandler>();
        return services;
    }
}
