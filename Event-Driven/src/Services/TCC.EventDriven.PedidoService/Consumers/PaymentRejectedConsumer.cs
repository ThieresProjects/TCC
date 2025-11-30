// ============================================================
// src/Services/PedidoService/Consumers/PagamentoRejectedConsumer.cs
// ============================================================
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PedidoService.Consumers;

public class PagamentoRejectedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PagamentoRejectedConsumer> _logger;

    public PagamentoRejectedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PagamentoRejectedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PagamentoRejectedEvent>(HandlePagamentoRejected);
        return Task.CompletedTask;
    }

    private async Task HandlePagamentoRejected(PagamentoRejectedEvent @event)
    {
        _logger.LogWarning($"Pagamento rejected for Pedido {@event.PedidoId}: {@event.Reason}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var Pedido = await context.Pedidos.FindAsync(@event.PedidoId);
            if (Pedido == null) return;

            Pedido.Status = StatusPedido.Cancelado;
            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new PedidoCancelledEvent
            {
                PedidoId = Pedido.Id,
                Reason = $"Pagamento rejected: {@event.Reason}",
                CancelledAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Pedido {@event.PedidoId} cancelled due to Pagamento rejection");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error cancelling Pedido {@event.PedidoId}");
        }
    }
}