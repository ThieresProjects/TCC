// ============================================================
// src/Services/PedidoService/Consumers/StockReservationFailedConsumer.cs
// ============================================================
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PedidoService.Consumers;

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
        _logger.LogWarning($"Stock reservation failed for Pedido {@event.PedidoId}: {@event.Reason}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var Pedido = await context.Pedidos.FindAsync(@event.PedidoId);
            if (Pedido == null) return;

            Pedido.Status = StatusPedido.Cancelado;
            await context.SaveChangesAsync();

            _logger.LogInformation($"Pedido {@event.PedidoId} cancelled due to stock unavailability");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelling Pedido {@event.PedidoId}");
        }
    }
}