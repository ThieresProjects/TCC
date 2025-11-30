using System;
using SistemaPedidos.Monolitico.Domain.Enums;

namespace SistemaPedidos.Monolitico.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public StatusPedido Status { get; set; } = StatusPedido.Pendente;
        public decimal ValorTotal { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        
        public virtual Cliente Cliente { get; set; } = null!;
        public virtual ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
        public virtual Pagamento? Pagamento { get; set; }
    }
}
