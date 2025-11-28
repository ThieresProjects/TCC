// ============================================================
// src/Shared/Database/Models/Payment.cs
// ============================================================
namespace RestaurantOrderSystem.Shared.Database.Models;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public PaymentType Type { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime PaymentDate { get; set; }

    public Order? Order { get; set; }
}

public enum PaymentType
{
    CreditCard = 0,
    DebitCard = 1,
    PIX = 2,
    Cash = 3
}

public enum PaymentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Refunded = 3
}