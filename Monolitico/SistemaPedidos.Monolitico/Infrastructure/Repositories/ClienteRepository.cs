using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Interfaces;
using SistemaPedidos.Monolitico.Infrastructure.Data;

namespace SistemaPedidos.Monolitico.Infrastructure.Repositories
{
    public class ClienteRepository : RepositoryBase<Cliente>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context) { }

        public async Task<Cliente?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
        }
    }
}
