using SistemaPedidos.Monolitico.Domain.Enums;

namespace SistemaPedidos.Monolitico.Application.DTOs
{
    public class CriarPedidoDto
    {
        public int ClienteId { get; set; }
        public List<ItemPedidoDto> Itens { get; set; } = new();
        public string? Observacoes { get; set; }
        public TipoPagamento TipoPagamento { get; set; }
    }

    public class ItemPedidoDto
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }

    public class PedidoResponseDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public DateTime DataPedido { get; set; }
        public StatusPedido Status { get; set; }
        public decimal ValorTotal { get; set; }
        public List<ItemPedidoResponseDto> Itens { get; set; } = new();
        public PagamentoResponseDto? Pagamento { get; set; }
    }

    public class ItemPedidoResponseDto
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PagamentoResponseDto
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public TipoPagamento Tipo { get; set; }
        public StatusPagamento Status { get; set; }
        public DateTime DataPagamento { get; set; }
    }
}
