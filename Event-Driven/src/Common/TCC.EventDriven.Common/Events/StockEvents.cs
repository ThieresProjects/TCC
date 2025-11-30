// ============================================================
// src/Common/Events/StockEvents.cs
// ============================================================
namespace TCC.EventDriven.Common.Events;

public class StockReservationRequestedEvent
{
    public int PedidoId { get; set; }
    public List<StockItemDto> Itens { get; set; } = new();
    public DateTime RequestedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockItemDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}

public class StockReservedEvent
{
    public int PedidoId { get; set; }
    public DateTime ReservedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockReservationFailedEvent
{
    public int PedidoId { get; set; }
    public List<int> UnavailableProdutoIds { get; set; } = new();
    public string Reason { get; set; } = string.Empty;
    public DateTime FailedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockReleasedEvent
{
    public int PedidoId { get; set; }
    public DateTime ReleasedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}