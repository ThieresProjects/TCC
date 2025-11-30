// ============================================================
// src/Common/Events/PedidoEvents.cs
// ============================================================
namespace TCC.EventDriven.Common.Events;

public class PedidoCreatedEvent
{
    public int PedidoId { get; set; }
    public int ClienteId { get; set; }
    public List<PedidoItemDto> Itens { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PedidoItemDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal UnitPrice { get; set; }
}

public class PedidoConfirmedEvent
{
    public int PedidoId { get; set; }
    public DateTime ConfirmedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PedidoCancelledEvent
{
    public int PedidoId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}