// ============================================================
// src/Services/PedidoService/Consumers/PagamentoApprovedConsumer.cs
// ============================================================
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PedidoService.Consumers;

public class PagamentoApprovedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PagamentoApprovedConsumer> _logger;

    public PagamentoApprovedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PagamentoApprovedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PaymentApprovedEvent>(HandlePagamentoApproved);
        return Task.CompletedTask;
    }

    private async Task HandlePagamentoApproved(PaymentApprovedEvent @event)
    {
        _logger.LogInformation($"Pagamento approved for Pedido {@event.PedidoId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var Pedido = await context.Pedidos.FindAsync(@event.PedidoId);
            if (Pedido == null) return;

            Pedido.Status = StatusPedido.Confirmado;
            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new PedidoConfirmedEvent
            {
                PedidoId = Pedido.Id,
                ConfirmedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Pedido {@event.PedidoId} confirmed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error confirming Pedido {@event.PedidoId}");
        }
    }
}