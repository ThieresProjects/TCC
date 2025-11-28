using Shared.Enums;

namespace Shared.DTOs;

public class ProcessarPagamentoRequest
{
    public int PedidoId { get; set; }
    public decimal Valor { get; set; }
    public TipoPagamento TipoPagamento { get; set; }
}

public class ProcessarPagamentoResponse
{
    public int PagamentoId { get; set; }
    public StatusPagamento Status { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}
