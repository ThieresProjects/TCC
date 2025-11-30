using SistemaPedidos.Monolitico.Domain.Entities;

namespace SistemaPedidos.Monolitico.Domain.Interfaces
{
    public interface IClienteRepository : IRepositoryBase<Cliente>
    {
        Task<Cliente?> GetByEmailAsync(string email);
    }
}
