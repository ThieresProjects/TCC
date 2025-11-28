// ============================================================
// src/Shared/Database/Models/Order.cs
// ============================================================
namespace RestaurantOrderSystem.Shared.Database.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;

    public Customer? Customer { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public Payment? Payment { get; set; }
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    InPreparation = 2,
    Ready = 3,
    Delivered = 4,
    Cancelled = 5
}