// ============================================================
// src/Services/OrderService/Consumers/PaymentRejectedConsumer.cs
// ============================================================
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.OrderService.Consumers;

public class PaymentRejectedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentRejectedConsumer> _logger;

    public PaymentRejectedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PaymentRejectedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PaymentRejectedEvent>(HandlePaymentRejected);
        return Task.CompletedTask;
    }

    private async Task HandlePaymentRejected(PaymentRejectedEvent @event)
    {
        _logger.LogWarning($"Payment rejected for Order {@event.OrderId}: {@event.Reason}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var order = await context.Orders.FindAsync(@event.OrderId);
            if (order == null) return;

            order.Status = OrderStatus.Cancelled;
            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new OrderCancelledEvent
            {
                OrderId = order.Id,
                Reason = $"Payment rejected: {@event.Reason}",
                CancelledAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Order {@event.OrderId} cancelled due to payment rejection");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelling Order {@event.OrderId}");
        }
    }
}