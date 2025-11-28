// ============================================================
// src/Services/OrderService/Consumers/StockReservedConsumer.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.OrderService.Consumers;

public class StockReservedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<StockReservedConsumer> _logger;

    public StockReservedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<StockReservedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<StockReservedEvent>(HandleStockReserved);
        return Task.CompletedTask;
    }

    private async Task HandleStockReserved(StockReservedEvent @event)
    {
        _logger.LogInformation($"Stock reserved for Order {@event.OrderId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var order = await context.Orders.FindAsync(@event.OrderId);
            if (order == null)
            {
                _logger.LogWarning($"Order {@event.OrderId} not found");
                return;
            }

            // Solicitar pagamento
            await _eventBus.PublishAsync(new PaymentRequestedEvent
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                PaymentType = "CreditCard",
                RequestedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Payment requested for Order {@event.OrderId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error handling stock reserved for Order {@event.OrderId}");
        }
    }
}