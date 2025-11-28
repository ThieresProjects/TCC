// ============================================================
// src/Common/Events/StockEvents.cs
// ============================================================
namespace RestaurantOrderSystem.Common.Events;

public class StockReservationRequestedEvent
{
    public int OrderId { get; set; }
    public List<StockItemDto> Items { get; set; } = new();
    public DateTime RequestedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class StockReservedEvent
{
    public int OrderId { get; set; }
    public DateTime ReservedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockReservationFailedEvent
{
    public int OrderId { get; set; }
    public List<int> UnavailableProductIds { get; set; } = new();
    public string Reason { get; set; } = string.Empty;
    public DateTime FailedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class StockReleasedEvent
{
    public int OrderId { get; set; }
    public DateTime ReleasedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}