// ============================================================
// src/Common/Messaging/MessagingExtensions.cs
// ============================================================
using Microsoft.Extensions.DependencyInjection;

namespace RestaurantOrderSystem.Common.Messaging;

public static class MessagingExtensions
{
    public static IServiceCollection AddRabbitMQEventBus(
        this IServiceCollection services, 
        string hostname = "localhost")
    {
        services.AddSingleton<IEventBus>(sp => 
            new RabbitMQEventBus(hostname));
        
        return services;
    }
}