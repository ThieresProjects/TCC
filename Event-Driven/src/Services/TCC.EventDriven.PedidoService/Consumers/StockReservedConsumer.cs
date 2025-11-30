// ============================================================
// src/Services/PedidoService/Consumers/StockReservedConsumer.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PedidoService.Consumers;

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
        _logger.LogInformation($"Stock reserved for Pedido {@event.PedidoId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var Pedido = await context.Pedidos.FindAsync(@event.PedidoId);
            if (Pedido == null)
            {
                _logger.LogWarning($"Pedido {@event.PedidoId} not found");
                return;
            }

            // Solicitar pagamento
            await _eventBus.PublishAsync(new PagamentoRequestedEvent
            {
                PedidoId = Pedido.Id,
                Amount = Pedido.ValorTotal,
                PagamentoType = "CreditCard",
                RequestedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Pagamento requested for Pedido {@event.PedidoId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error handling stock reserved for Pedido {@event.PedidoId}");
        }
    }
}