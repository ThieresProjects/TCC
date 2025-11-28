// ============================================================
// src/Services/OrderService/Consumers/StockReservationFailedConsumer.cs
// ============================================================
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.OrderService.Consumers;

public class StockReservationFailedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<StockReservationFailedConsumer> _logger;

    public StockReservationFailedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<StockReservationFailedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<StockReservationFailedEvent>(HandleStockReservationFailed);
        return Task.CompletedTask;
    }

    private async Task HandleStockReservationFailed(StockReservationFailedEvent @event)
    {
        _logger.LogWarning($"Stock reservation failed for Order {@event.OrderId}: {@event.Reason}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var order = await context.Orders.FindAsync(@event.OrderId);
            if (order == null) return;

            order.Status = OrderStatus.Cancelled;
            await context.SaveChangesAsync();

            _logger.LogInformation($"Order {@event.OrderId} cancelled due to stock unavailability");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelling Order {@event.OrderId}");
        }
    }
}