// ============================================================
// src/Shared/Database/Models/Pagamento.cs
// ============================================================
namespace TCC.EventDriven.Shared.Database.Models;

public class Pagamento
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public decimal Valor { get; set; }
    public TipoPagamento Tipo { get; set; }
    public StatusPagamento Status { get; set; }
    public DateTime DataPagamento { get; set; }
    public Pedido? Pedido { get; set; }
}

public enum TipoPagamento
{    
    CartaoCredito = 0,
    CartaoDebito = 1,
    PIX = 2,
    Dinheiro = 3
}

public enum StatusPagamento
{
    Pendente = 0,
    Aprovado = 1,
    Rejeitado = 2,
    Recusado = 3
}