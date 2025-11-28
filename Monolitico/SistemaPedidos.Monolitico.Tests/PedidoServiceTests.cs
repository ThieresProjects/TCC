using Xunit;
using Moq;
using FluentAssertions;
using SistemaPedidos.Monolitico.Application.Services;
using SistemaPedidos.Monolitico.Application.DTOs;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Enums;
using SistemaPedidos.Monolitico.Domain.Interfaces;

namespace SistemaPedidos.Monolitico.Tests
{
    public class PedidoServiceTests
    {
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IProdutoRepository> _produtoRepoMock;
        private readonly Mock<IClienteRepository> _clienteRepoMock;
        private readonly PedidoService _service;

        public PedidoServiceTests()
        {
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _produtoRepoMock = new Mock<IProdutoRepository>();
            _clienteRepoMock = new Mock<IClienteRepository>();
            _service = new PedidoService(_pedidoRepoMock.Object, _produtoRepoMock.Object, _clienteRepoMock.Object);
        }

        [Fact]
        public async Task CriarPedido_ComClienteValido_DeveCriarPedido()
        {
            // Arrange
            var cliente = new Cliente { Id = 1, Nome = "Teste", Email = "teste@email.com" };
            var produto = new Produto { Id = 1, Nome = "Produto 1", Preco = 50m, QuantidadeEstoque = 10, Disponivel = true };
            
            _clienteRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(cliente);
            _produtoRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(produto);
            _pedidoRepoMock.Setup(x => x.AddAsync(It.IsAny<Pedido>())).ReturnsAsync((Pedido p) => { p.Id = 1; return p; });
            _pedidoRepoMock.Setup(x => x.GetComDetalhesAsync(1)).ReturnsAsync(new Pedido 
            { 
                Id = 1, 
                ClienteId = 1, 
                Cliente = cliente,
                Status = StatusPedido.Confirmado,
                ValorTotal = 150m,
                Itens = new List<ItemPedido>
                {
                    new ItemPedido { ProdutoId = 1, Produto = produto, Quantidade = 3, PrecoUnitario = 50m, Subtotal = 150m }
                }
            });

            var dto = new CriarPedidoDto
            {
                ClienteId = 1,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 3 } },
                TipoPagamento = TipoPagamento.PIX
            };

            // Act
            var resultado = await _service.CriarPedidoAsync(dto);

            // Assert
            resultado.Should().NotBeNull();
            resultado.ClienteId.Should().Be(1);
            resultado.ValorTotal.Should().Be(150m);
        }

        [Fact]
        public async Task CriarPedido_ComClienteInvalido_DeveLancarExcecao()
        {
            // Arrange
            _clienteRepoMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Cliente?)null);

            var dto = new CriarPedidoDto
            {
                ClienteId = 999,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 1 } }
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.CriarPedidoAsync(dto));
        }

        [Fact]
        public async Task CriarPedido_ComEstoqueInsuficiente_DeveLancarExcecao()
        {
            // Arrange
            var cliente = new Cliente { Id = 1, Nome = "Teste", Email = "teste@email.com" };
            var produto = new Produto { Id = 1, Nome = "Produto 1", Preco = 50m, QuantidadeEstoque = 2, Disponivel = true };
            
            _clienteRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(cliente);
            _produtoRepoMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(produto);

            var dto = new CriarPedidoDto
            {
                ClienteId = 1,
                Itens = new List<ItemPedidoDto> { new ItemPedidoDto { ProdutoId = 1, Quantidade = 10 } }
            };

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.CriarPedidoAsync(dto));
        }
    }
}
