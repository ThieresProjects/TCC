using Shared.Enums;

namespace PedidoService.DTOs;

public class PedidoDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime DataPedido { get; set; }
    public StatusPedido Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string? Observacoes { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();
}

public class ItemPedidoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class CreatePedidoDto
{
    public int ClienteId { get; set; }
    public string? Observacoes { get; set; }
    public TipoPagamento TipoPagamento { get; set; }
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}

public class CreateItemPedidoDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
