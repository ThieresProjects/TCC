using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Interfaces;
using SistemaPedidos.Monolitico.Infrastructure.Data;

namespace SistemaPedidos.Monolitico.Infrastructure.Repositories
{
    public class PedidoRepository : RepositoryBase<Pedido>, IPedidoRepository
    {
        public PedidoRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId)
        {
            return await _dbSet
                .Where(p => p.ClienteId == clienteId)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }

        public async Task<Pedido?> GetComDetalhesAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
