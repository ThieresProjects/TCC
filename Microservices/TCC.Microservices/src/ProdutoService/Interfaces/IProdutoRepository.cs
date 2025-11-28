using ProdutoService.Models;

namespace ProdutoService.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> GetAllAsync();
    Task<Produto?> GetByIdAsync(int id);
    Task<List<Produto>> GetByIdsAsync(List<int> ids);
    Task<Produto> CreateAsync(Produto produto);
    Task<Produto> UpdateAsync(Produto produto);
    Task<bool> AtualizarEstoqueAsync(int produtoId, int quantidade);
    Task<bool> ReservarEstoqueAsync(Dictionary<int, int> itens);
}
