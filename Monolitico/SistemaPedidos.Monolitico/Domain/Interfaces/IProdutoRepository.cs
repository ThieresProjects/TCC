using SistemaPedidos.Monolitico.Domain.Entities;

namespace SistemaPedidos.Monolitico.Domain.Interfaces
{
    public interface IProdutoRepository : IRepositoryBase<Produto>
    {
        Task<IEnumerable<Produto>> GetDisponiveisAsync();
    }
}
