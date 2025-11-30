// ============================================================
// src/Shared/Database/Models/Pedido.cs
// ============================================================
namespace TCC.EventDriven.Shared.Database.Models;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataPedido { get; set; }
    public StatusPedido Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string Observacoes { get; set; } = string.Empty;

    public Cliente? Cliente { get; set; }
    public List<ItemPedido> Itens { get; set; } = new();
    public Pagamento? Pagamento { get; set; }
}

public enum StatusPedido
{
    Pendente = 0,
    Confirmado = 1,
    EmPreparacao = 2,
    Pronto = 3,
    Entregue = 4,
    Cancelado = 5
}