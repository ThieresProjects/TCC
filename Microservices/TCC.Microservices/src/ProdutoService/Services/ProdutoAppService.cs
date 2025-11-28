using ProdutoService.DTOs;
using ProdutoService.Interfaces;
using ProdutoService.Models;
using Shared.DTOs;

namespace ProdutoService.Services;

public class ProdutoAppService
{
    private readonly IProdutoRepository _repository;

    public ProdutoAppService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProdutoDto>> GetAllAsync()
    {
        var produtos = await _repository.GetAllAsync();
        return produtos.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            QuantidadeEstoque = p.QuantidadeEstoque,
            Disponivel = p.Disponivel
        });
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var produto = await _repository.GetByIdAsync(id);
        if (produto == null) return null;

        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEstoque = produto.QuantidadeEstoque,
            Disponivel = produto.Disponivel
        };
    }

    public async Task<ProdutoDto> CreateAsync(CreateProdutoDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            QuantidadeEstoque = dto.QuantidadeEstoque,
            Disponivel = dto.QuantidadeEstoque > 0
        };

        var criado = await _repository.CreateAsync(produto);

        return new ProdutoDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Descricao = criado.Descricao,
            Preco = criado.Preco,
            QuantidadeEstoque = criado.QuantidadeEstoque,
            Disponivel = criado.Disponivel
        };
    }

    public async Task<List<ProdutoDisponibilidadeDto>> ValidarDisponibilidadeAsync(ValidacaoEstoqueRequest request)
    {
        var ids = request.Itens.Select(i => i.ProdutoId).ToList();
        var produtos = await _repository.GetByIdsAsync(ids);

        var resultado = new List<ProdutoDisponibilidadeDto>();

        foreach (var item in request.Itens)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == item.ProdutoId);
            if (produto == null)
            {
                resultado.Add(new ProdutoDisponibilidadeDto
                {
                    ProdutoId = item.ProdutoId,
                    Nome = "Produto não encontrado",
                    Disponivel = false,
                    QuantidadeDisponivel = 0,
                    Preco = 0
                });
            }
            else
            {
                resultado.Add(new ProdutoDisponibilidadeDto
                {
                    ProdutoId = produto.Id,
                    Nome = produto.Nome,
                    Disponivel = produto.QuantidadeEstoque >= item.Quantidade,
                    QuantidadeDisponivel = produto.QuantidadeEstoque,
                    Preco = produto.Preco
                });
            }
        }

        return resultado;
    }

    public async Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        var itens = request.Itens.ToDictionary(i => i.ProdutoId, i => i.Quantidade);
        return await _repository.ReservarEstoqueAsync(itens);
    }
}
