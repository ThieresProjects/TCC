namespace Shared.DTOs;

public class ValidacaoEstoqueRequest
{
    public List<ItemValidacao> Itens { get; set; } = new();
}

public class ItemValidacao
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
