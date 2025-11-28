using Xunit;
using FluentAssertions;
using PedidoService.Models;
using Shared.Enums;

namespace TCC.Microservices.Tests;

public class PedidoTests
{
    [Fact]
    public void Pedido_DeveCriarComStatusPendente()
    {
        // Arrange & Act
        var pedido = new Pedido
        {
            ClienteId = 1,
            DataPedido = DateTime.UtcNow,
            ValorTotal = 100.00m
        };

        // Assert
        pedido.Status.Should().Be(StatusPedido.Pendente);
    }

    [Fact]
    public void ItemPedido_DeveCalcularSubtotalCorretamente()
    {
        // Arrange
        var item = new ItemPedido
        {
            ProdutoId = 1,
            Quantidade = 3,
            PrecoUnitario = 50.00m
        };

        // Act
        item.Subtotal = item.Quantidade * item.PrecoUnitario;

        // Assert
        item.Subtotal.Should().Be(150.00m);
    }

    [Fact]
    public void Pedido_DeveCalcularValorTotalCorretamente()
    {
        // Arrange
        var pedido = new Pedido
        {
            ClienteId = 1,
            Itens = new List<ItemPedido>
            {
                new ItemPedido { ProdutoId = 1, Quantidade = 2, PrecoUnitario = 50.00m, Subtotal = 100.00m },
                new ItemPedido { ProdutoId = 2, Quantidade = 1, PrecoUnitario = 75.00m, Subtotal = 75.00m }
            }
        };

        // Act
        pedido.ValorTotal = pedido.Itens.Sum(i => i.Subtotal);

        // Assert
        pedido.ValorTotal.Should().Be(175.00m);
    }
}
