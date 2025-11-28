using Shared.DTOs;

namespace PedidoService.Interfaces;

public interface IPagamentoServiceClient
{
    Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request);
}
