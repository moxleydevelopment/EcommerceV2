using System.Text.Json.Serialization;
using BasketComponent.Repositories;
using BasketComponent.IntegrationEvents.EventHandling;
using BasketComponent.IntegrationEvents.EventHandling.Events;
using Ecommerce.ServiceDefaults;

namespace BasketComponent.Extensions;

public static class Extensions
{
    public static void AddApplicationServices(this IHostApplicationBuilder builder)
    {
        //builder.AddDefaultAuthentication();

        builder.AddRedis("redis");
        builder.Services.AddGrpc();

        // was singleton
        builder.Services.AddTransient<IBasketRepository, RedisBasketRepository>();

        builder.AddRabbitMqEventBus("EventBus")
               .AddSubscription<OrderStartedIntegrationEvent, OrderStartedIntegrationEventHandler>()
               .ConfigureJsonOptions(options => options.TypeInfoResolverChain.Add(IntegrationEventContext.Default));
    }
}

[JsonSerializable(typeof(OrderStartedIntegrationEvent))]
partial class IntegrationEventContext : JsonSerializerContext
{

}
