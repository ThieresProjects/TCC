using System;
using SistemaPedidos.Monolitico.Domain.Enums;

namespace SistemaPedidos.Monolitico.Domain.Entities
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento Tipo { get; set; }
        public StatusPagamento Status { get; set; }
        public DateTime DataPagamento { get; set; }
        
        public virtual Pedido Pedido { get; set; } = null!;
    }
}
