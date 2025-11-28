using Shared.DTOs;

namespace PedidoService.Interfaces;

public interface IProdutoServiceClient
{
    Task<List<ProdutoDisponibilidadeDto>> ValidarEstoqueAsync(ValidacaoEstoqueRequest request);
    Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request);
}
