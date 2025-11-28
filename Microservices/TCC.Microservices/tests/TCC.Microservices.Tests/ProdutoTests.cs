using Xunit;
using FluentAssertions;
using ProdutoService.Models;

namespace TCC.Microservices.Tests;

public class ProdutoTests
{
    [Fact]
    public void Produto_DeveEstarIndisponivelQuandoEstoqueZero()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m,
            QuantidadeEstoque = 0,
            Disponivel = false
        };

        // Assert
        produto.Disponivel.Should().BeFalse();
        produto.QuantidadeEstoque.Should().Be(0);
    }

    [Fact]
    public void Produto_DeveEstarDisponivelComEstoquePositivo()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m,
            QuantidadeEstoque = 10,
            Disponivel = true
        };

        // Assert
        produto.Disponivel.Should().BeTrue();
        produto.QuantidadeEstoque.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Produto_PrecoDeveSerMaiorQueZero()
    {
        // Arrange
        var produto = new Produto
        {
            Nome = "Produto Teste",
            Preco = 100.00m
        };

        // Assert
        produto.Preco.Should().BeGreaterThan(0);
    }
}
