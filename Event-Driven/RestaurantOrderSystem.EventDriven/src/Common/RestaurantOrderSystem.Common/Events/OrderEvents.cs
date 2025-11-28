// ============================================================
// src/Common/Events/OrderEvents.cs
// ============================================================
namespace RestaurantOrderSystem.Common.Events;

public class OrderCreatedEvent
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class OrderConfirmedEvent
{
    public int OrderId { get; set; }
    public DateTime ConfirmedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class OrderCancelledEvent
{
    public int OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}