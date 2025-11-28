namespace Shared.DTOs;

public class ProdutoDisponibilidadeDto
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeDisponivel { get; set; }
    public bool Disponivel { get; set; }
    public decimal Preco { get; set; }
}
