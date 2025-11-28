// ============================================================
// src/Shared/Database/Models/OrderItem.cs
// ============================================================
namespace RestaurantOrderSystem.Shared.Database.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }
}
