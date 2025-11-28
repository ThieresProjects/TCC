// ============================================================
// src/Shared/Database/Models/Customer.cs
// ============================================================
namespace RestaurantOrderSystem.Shared.Database.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}