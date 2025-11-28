// ============================================================
// src/Services/PaymentService/Consumers/PaymentRequestedConsumer.cs
// ============================================================
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.PaymentService.Consumers;

public class PaymentRequestedConsumer : BackgroundService
{
    private readonly IEventBus _eventBus;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PaymentRequestedConsumer> _logger;

    public PaymentRequestedConsumer(
        IEventBus eventBus,
        IServiceProvider serviceProvider,
        ILogger<PaymentRequestedConsumer> logger)
    {
        _eventBus = eventBus;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _eventBus.Subscribe<PaymentRequestedEvent>(HandlePaymentRequested);
        return Task.CompletedTask;
    }

    private async Task HandlePaymentRequested(PaymentRequestedEvent @event)
    {
        _logger.LogInformation($"Processing payment for Order {@event.OrderId}");

        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();

        try
        {
            // Criar registro de pagamento
            var payment = new Payment
            {
                OrderId = @event.OrderId,
                Amount = @event.Amount,
                Type = Enum.Parse<PaymentType>(@event.PaymentType, true),
                Status = PaymentStatus.Pending,
                PaymentDate = DateTime.UtcNow
            };

            context.Payments.Add(payment);
            await context.SaveChangesAsync();

            // Simular processamento do pagamento (70% aprovação, 30% rejeição)
            await Task.Delay(1000); // Simula latência de gateway

            var random = new Random();
            var isApproved = random.Next(100) < 70; // 70% de aprovação

            if (isApproved)
            {
                payment.Status = PaymentStatus.Approved;
                await context.SaveChangesAsync();

                await _eventBus.PublishAsync(new PaymentApprovedEvent
                {
                    PaymentId = payment.Id,
                    OrderId = payment.OrderId,
                    Amount = payment.Amount,
                    ApprovedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogInformation($"Payment approved for Order {@event.OrderId}");
            }
            else
            {
                payment.Status = PaymentStatus.Rejected;
                await context.SaveChangesAsync();

                await _eventBus.PublishAsync(new PaymentRejectedEvent
                {
                    PaymentId = payment.Id,
                    OrderId = payment.OrderId,
                    Reason = "Insufficient funds or card declined",
                    RejectedAt = DateTime.UtcNow,
                    CorrelationId = @event.CorrelationId
                });

                _logger.LogWarning($"Payment rejected for Order {@event.OrderId}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error processing payment for Order {@event.OrderId}");

            // Em caso de erro, publica rejeição
            await _eventBus.PublishAsync(new PaymentRejectedEvent
            {
                PaymentId = 0,
                OrderId = @event.OrderId,
                Reason = $"System error: {ex.Message}",
                RejectedAt = DateTime.UtcNow,
                CorrelationId = @event.CorrelationId
            });
        }
    }
}