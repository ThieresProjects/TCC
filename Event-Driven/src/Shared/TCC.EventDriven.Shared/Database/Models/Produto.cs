// ============================================================
// src/Shared/Database/Models/Produto.cs
// ============================================================
namespace TCC.EventDriven.Shared.Database.Models;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public bool Disponivel { get; set; }
}