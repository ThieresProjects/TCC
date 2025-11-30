// ============================================================
// src/Shared/Database/Models/Cliente.cs
// ============================================================
namespace TCC.EventDriven.Shared.Database.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
}