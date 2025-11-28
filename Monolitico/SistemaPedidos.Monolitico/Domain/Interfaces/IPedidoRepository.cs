using SistemaPedidos.Monolitico.Domain.Entities;

namespace SistemaPedidos.Monolitico.Domain.Interfaces
{
    public interface IPedidoRepository : IRepositoryBase<Pedido>
    {
        Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId);
        Task<Pedido?> GetComDetalhesAsync(int id);
    }
}
