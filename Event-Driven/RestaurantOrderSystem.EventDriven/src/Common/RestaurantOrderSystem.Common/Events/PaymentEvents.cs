// ============================================================
// src/Common/Events/PaymentEvents.cs
// ============================================================
namespace RestaurantOrderSystem.Common.Events;

public class PaymentRequestedEvent
{
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentType { get; set; } = "CreditCard";
    public DateTime RequestedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PaymentApprovedEvent
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime ApprovedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}

public class PaymentRejectedEvent
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime RejectedAt { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}