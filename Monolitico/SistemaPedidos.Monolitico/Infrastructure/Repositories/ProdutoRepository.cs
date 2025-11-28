using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Interfaces;
using SistemaPedidos.Monolitico.Infrastructure.Data;

namespace SistemaPedidos.Monolitico.Infrastructure.Repositories
{
    public class ProdutoRepository : RepositoryBase<Produto>, IProdutoRepository
    {
        public ProdutoRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Produto>> GetDisponiveisAsync()
        {
            return await _dbSet.Where(p => p.Disponivel && p.QuantidadeEstoque > 0).ToListAsync();
        }
    }
}
