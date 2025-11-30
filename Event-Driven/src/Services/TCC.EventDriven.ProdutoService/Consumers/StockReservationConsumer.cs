// ============================================================
// src/Services/ProdutoService/Consumers/StockReservationConsumer.cs
// ============================================================
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;

namespace TCC.EventDriven.ProdutoService.Consumers;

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
        _eventBus.Subscribe<PedidoCancelledEvent>(HandlePedidoCancellation);

        return Task.CompletedTask;
    }

    private async Task HandleStockReservation(StockReservationRequestedEvent @event)
    {
        _logger.LogInformation($"Processing stock reservation for Pedido {@event.PedidoId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var ProdutoIds = @event.Itens.Select(i => i.ProdutoId).ToList();
            var Produtos = await context.Produtos
                .Where(p => ProdutoIds.Contains(p.Id))
                .ToListAsync();

            // Verifica disponibilidade
            var unavailableProdutos = new List<int>();

            foreach (var item in @event.Itens)
            {
                var Produto = Produtos.FirstOrDefault(p => p.Id == item.ProdutoId);

                if (Produto == null ||
                    !Produto.Disponivel ||
                    Produto.QuantidadeEstoque < item.Quantidade)
                {
                    unavailableProdutos.Add(item.ProdutoId);
                }
            }

            if (unavailableProdutos.Any())
            {
                // Falha na reserva
                await _eventBus.PublishAsync(new StockReservationFailedEvent
                {
                    PedidoId = @event.PedidoId,
                    UnavailableProdutoIds = unavailableProdutos,
                    Reason = "Insufficient stock or Produto unavailable",
                    FailedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogWarning($"Stock reservation failed for Pedido {@event.PedidoId}");
                return;
            }

            // Reserva o estoque
            foreach (var item in @event.Itens)
            {
                var Produto = Produtos.First(p => p.Id == item.ProdutoId);
                Produto.QuantidadeEstoque -= item.Quantidade;
            }

            await context.SaveChangesAsync();

            // Publica evento de sucesso
            await _eventBus.PublishAsync(new StockReservedEvent
            {
                PedidoId = @event.PedidoId,
                ReservedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Stock reserved successfully for Pedido {@event.PedidoId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error reserving stock for Pedido {@event.PedidoId}");

            await _eventBus.PublishAsync(new StockReservationFailedEvent
            {
                PedidoId = @event.PedidoId,
                UnavailableProdutoIds = new List<int>(),
                Reason = $"System error: {ex.Message}",
                FailedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });
        }
    }

    private async Task HandlePedidoCancellation(PedidoCancelledEvent @event)
    {
        _logger.LogInformation($"Releasing stock for cancelled Pedido {@event.PedidoId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            var PedidoItens = await context.ItensPedido
                .Where(oi => oi.PedidoId == @event.PedidoId)
                .ToListAsync();

            foreach (var item in PedidoItens)
            {
                var Produto = await context.Produtos.FindAsync(item.ProdutoId);
                if (Produto != null)
                {
                    Produto.QuantidadeEstoque += item.Quantidade;
                }
            }

            await context.SaveChangesAsync();

            await _eventBus.PublishAsync(new StockReleasedEvent
            {
                PedidoId = @event.PedidoId,
                ReleasedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });

            _logger.LogInformation($"Stock released for Pedido {@event.PedidoId}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error releasing stock for Pedido {@event.PedidoId}");
        }
    }
}