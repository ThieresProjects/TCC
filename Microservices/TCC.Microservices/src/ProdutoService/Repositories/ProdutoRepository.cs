using Microsoft.EntityFrameworkCore;
using ProdutoService.Data;
using ProdutoService.Interfaces;
using ProdutoService.Models;

namespace ProdutoService.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly ProdutoContext _context;

    public ProdutoRepository(ProdutoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _context.Produtos.AsNoTracking().ToListAsync();
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task<List<Produto>> GetByIdsAsync(List<int> ids)
    {
        return await _context.Produtos
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<Produto> CreateAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<Produto> UpdateAsync(Produto produto)
    {
        _context.Entry(produto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<bool> AtualizarEstoqueAsync(int produtoId, int quantidade)
    {
        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto == null) return false;

        produto.QuantidadeEstoque += quantidade;
        produto.Disponivel = produto.QuantidadeEstoque > 0;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReservarEstoqueAsync(Dictionary<int, int> itens)
    {
        foreach (var item in itens)
        {
            var produto = await _context.Produtos.FindAsync(item.Key);
            if (produto == null || produto.QuantidadeEstoque < item.Value)
                return false;

            produto.QuantidadeEstoque -= item.Value;
            produto.Disponivel = produto.QuantidadeEstoque > 0;
        }

        await _context.SaveChangesAsync();
        return true;
    }
}
