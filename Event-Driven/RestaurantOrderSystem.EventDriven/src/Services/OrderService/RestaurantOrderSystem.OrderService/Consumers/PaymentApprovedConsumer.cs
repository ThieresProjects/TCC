// ============================================================
// src/Services/OrderService/Consumers/PaymentApprovedConsumer.cs
// ============================================================
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.OrderService.Consumers;

public class PaymentApprovedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentApprovedConsumer> _logger;

    public PaymentApprovedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PaymentApprovedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PaymentApprovedEvent>(HandlePaymentApproved);
        return Task.CompletedTask;
    }

    private async Task HandlePaymentApproved(PaymentApprovedEvent @event)
    {
        _logger.LogInformation($"Payment approved for Order {@event.OrderId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var order = await context.Orders.FindAsync(@event.OrderId);
            if (order == null) return;

            order.Status = OrderStatus.Confirmed;
            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new OrderConfirmedEvent
            {
                OrderId = order.Id,
                ConfirmedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Order {@event.OrderId} confirmed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error confirming Order {@event.OrderId}");
        }
    }
}