// ============================================================
// src/Services/PagamentoService/Consumers/PagamentoRequestedConsumer.cs
// ============================================================
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PagamentoService.Consumers;

public class PagamentoRequestedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PagamentoRequestedConsumer> _logger;

    public PagamentoRequestedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PagamentoRequestedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PagamentoRequestedEvent>(HandlePagamentoRequested);
        return Task.CompletedTask;
    }

    private async Task HandlePagamentoRequested(PagamentoRequestedEvent @event)
    {
        _logger.LogInformation($"Processing Pagamento for Pedido {@event.PedidoId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            // Criar registro de pagamento
            var Pagamento = new Pagamento
            {
                PedidoId = @event.PedidoId,
                Valor = @event.Amount,
                Tipo = Enum.Parse<TipoPagamento>(@event.PagamentoType, true),
                Status = StatusPagamento.Pendente,
                DataPagamento = DateTime.UtcNow
            };

            context.Pagamentos.Add(Pagamento);
            await context.SaveChangesAsync();

            // Simular processamento do pagamento (70% aprovação, 30% rejeição)
            await Task.Delay(1000); // Simula latência de gateway

            var random = new Random();
            var isApproved = random.Next(100) < 70; // 70% de aprovação

            if (isApproved)
            {
                Pagamento.Status = StatusPagamento.Aprovado;
                await context.SaveChangesAsync();

                await _eventBus.PublishAsync(new PaymentApprovedEvent
                {
                    PagamentoId = Pagamento.Id,
                    PedidoId = Pagamento.PedidoId,
                    Amount = Pagamento.Valor,
                    ApprovedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogInformation($"Pagamento approved for Pedido {@event.PedidoId}");
            }
            else
            {
                Pagamento.Status = StatusPagamento.Rejeitado;
                await context.SaveChangesAsync();

                await _eventBus.PublishAsync(new PagamentoRejectedEvent
                {
                    PagamentoId = Pagamento.Id,
                    PedidoId = Pagamento.PedidoId,
                    Reason = "Insufficient funds or card declined",
                    RejectedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogWarning($"Pagamento rejected for Pedido {@event.PedidoId}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error processing Pagamento for Pedido {@event.PedidoId}");

            // Em caso de erro, publica rejeição
            await _eventBus.PublishAsync(new PagamentoRejectedEvent
            {
                PagamentoId = 0,
                PedidoId = @event.PedidoId,
                Reason = $"System error: {ex.Message}",
                RejectedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });
        }
    }
}