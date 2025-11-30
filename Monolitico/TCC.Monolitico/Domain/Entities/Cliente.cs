using System;

namespace SistemaPedidos.Monolitico.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        
        public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
