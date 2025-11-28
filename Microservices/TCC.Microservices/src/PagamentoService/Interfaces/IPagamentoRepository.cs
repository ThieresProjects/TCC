using PagamentoService.Models;

namespace PagamentoService.Interfaces;

public interface IPagamentoRepository
{
    Task<Pagamento?> GetByIdAsync(int id);
    Task<Pagamento?> GetByPedidoIdAsync(int pedidoId);
    Task<Pagamento> CreateAsync(Pagamento pagamento);
    Task<Pagamento> UpdateAsync(Pagamento pagamento);
}
