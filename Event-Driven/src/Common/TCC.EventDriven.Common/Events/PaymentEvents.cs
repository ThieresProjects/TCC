// ============================================================
// src/Common/Events/PagamentoEvents.cs
// ============================================================
namespace TCC.EventDriven.Common.Events;

public class PagamentoRequestedEvent
{
    public int PedidoId { get; set; }
    public decimal Amount { get; set; }
    public string PagamentoType { get; set; } = "CreditCard";
    public DateTime RequestedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PaymentApprovedEvent
{
    public int PagamentoId { get; set; }
    public int PedidoId { get; set; }
    public decimal Amount { get; set; }
    public DateTime ApprovedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PagamentoRejectedEvent
{
    public int PagamentoId { get; set; }
    public int PedidoId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime RejectedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}