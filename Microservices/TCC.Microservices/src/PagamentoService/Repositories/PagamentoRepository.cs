using Microsoft.EntityFrameworkCore;
using PagamentoService.Data;
using PagamentoService.Interfaces;
using PagamentoService.Models;

namespace PagamentoService.Repositories;

public class PagamentoRepository : IPagamentoRepository
{
    private readonly PagamentoContext _context;

    public PagamentoRepository(PagamentoContext context)
    {
        _context = context;
    }

    public async Task<Pagamento?> GetByIdAsync(int id)
    {
        return await _context.Pagamentos.FindAsync(id);
    }

    public async Task<Pagamento?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _context.Pagamentos
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<Pagamento> CreateAsync(Pagamento pagamento)
    {
        _context.Pagamentos.Add(pagamento);
        await _context.SaveChangesAsync();
        return pagamento;
    }

    public async Task<Pagamento> UpdateAsync(Pagamento pagamento)
    {
        _context.Entry(pagamento).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return pagamento;
    }
}
