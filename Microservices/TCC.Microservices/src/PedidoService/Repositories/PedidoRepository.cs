using Microsoft.EntityFrameworkCore;
using PedidoService.Data;
using PedidoService.Interfaces;
using PedidoService.Models;

namespace PedidoService.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly PedidoContext _context;

    public PedidoRepository(PedidoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pedido>> GetAllAsync()
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .AsNoTracking()
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Pedido>> GetByClienteIdAsync(int clienteId)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<Pedido> CreateAsync(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }

    public async Task<Pedido> UpdateAsync(Pedido pedido)
    {
        _context.Entry(pedido).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return pedido;
    }
}
