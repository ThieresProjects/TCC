// ============================================================
// src/Services/ProductService/Consumers/StockReservationConsumer.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;

namespace RestaurantOrderSystem.ProductService.Consumers;

public class StockReservationConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<StockReservationConsumer> _logger;

    public StockReservationConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<StockReservationConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<StockReservationRequestedEvent>(HandleStockReservation);
        _eventBus.Subscribe<OrderCancelledEvent>(HandleOrderCancellation);

        return Task.CompletedTask;
    }

    private async Task HandleStockReservation(StockReservationRequestedEvent @event)
    {
        _logger.LogInformation($"Processing stock reservation for Order {@event.OrderId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var productIds = @event.Items.Select(i => i.ProductId).ToList();
            var products = await context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            // Verifica disponibilidade
            var unavailableProducts = new List<int>();

            foreach (var item in @event.Items)
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);

                if (product == null ||
                    !product.IsAvailable ||
                    product.StockQuantity < item.Quantity)
                {
                    unavailableProducts.Add(item.ProductId);
                }
            }

            if (unavailableProducts.Any())
            {
                // Falha na reserva
                await _eventBus.PublishAsync(new StockReservationFailedEvent
                {
                    OrderId = @event.OrderId,
                    UnavailableProductIds = unavailableProducts,
                    Reason = "Insufficient stock or product unavailable",
                    FailedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogWarning($"Stock reservation failed for Order {@event.OrderId}");
                return;
            }

            // Reserva o estoque
            foreach (var item in @event.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                product.StockQuantity -= item.Quantity;
            }

            await context.SaveChangesAsync();

            // Publica evento de sucesso
            await _eventBus.PublishAsync(new StockReservedEvent
            {
                OrderId = @event.OrderId,
                ReservedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Stock reserved successfully for Order {@event.OrderId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error reserving stock for Order {@event.OrderId}");

            await _eventBus.PublishAsync(new StockReservationFailedEvent
            {
                OrderId = @event.OrderId,
                UnavailableProductIds = new List<int>(),
                Reason = $"System error: {ex.Message}",
                FailedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });
        }
    }

    private async Task HandleOrderCancellation(OrderCancelledEvent @event)
    {
        _logger.LogInformation($"Releasing stock for cancelled Order {@event.OrderId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var orderItems = await context.OrderItems
                .Where(oi => oi.OrderId == @event.OrderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                var product = await context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                }
            }

            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new StockReleasedEvent
            {
                OrderId = @event.OrderId,
                ReleasedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Stock released for Order {@event.OrderId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error releasing stock for Order {@event.OrderId}");
        }
    }
}