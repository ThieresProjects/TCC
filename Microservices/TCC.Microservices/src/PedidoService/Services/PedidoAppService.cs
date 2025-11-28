using PedidoService.DTOs;
using PedidoService.Interfaces;
using PedidoService.Models;
using Shared.DTOs;
using Shared.Enums;

namespace PedidoService.Services;

public class PedidoAppService
{
    private readonly IPedidoRepository _repository;
    private readonly IProdutoServiceClient _produtoClient;
    private readonly IPagamentoServiceClient _pagamentoClient;
    private readonly ILogger<PedidoAppService> _logger;

    public PedidoAppService(
        IPedidoRepository repository,
        IProdutoServiceClient produtoClient,
        IPagamentoServiceClient pagamentoClient,
        ILogger<PedidoAppService> logger)
    {
        _repository = repository;
        _produtoClient = produtoClient;
        _pagamentoClient = pagamentoClient;
        _logger = logger;
    }

    public async Task<PedidoDto> CreateAsync(CreatePedidoDto dto)
    {
        // 1. Validar estoque
        var validacaoRequest = new ValidacaoEstoqueRequest
        {
            Itens = dto.Itens.Select(i => new ItemValidacao
            {
                ProdutoId = i.ProdutoId,
                Quantidade = i.Quantidade
            }).ToList()
        };

        var produtosValidados = await _produtoClient.ValidarEstoqueAsync(validacaoRequest);
        
        var produtosIndisponiveis = produtosValidados.Where(p => !p.Disponivel).ToList();
        if (produtosIndisponiveis.Any())
        {
            throw new InvalidOperationException(
                $"Produtos indisponíveis: {string.Join(", ", produtosIndisponiveis.Select(p => p.Nome))}");
        }

        // 2. Calcular valor total
        decimal valorTotal = 0;
        var itens = new List<ItemPedido>();

        foreach (var item in dto.Itens)
        {
            var produto = produtosValidados.First(p => p.ProdutoId == item.ProdutoId);
            var subtotal = produto.Preco * item.Quantidade;
            valorTotal += subtotal;

            //  Adicionar após calcular valorTotal (linha ~50)
            if (valorTotal > 100)
            {
                valorTotal *= 0.95m; // 5% de desconto
            }

            itens.Add(new ItemPedido
            {
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade,
                PrecoUnitario = produto.Preco,
                Subtotal = subtotal
            });
        }

        // 3. Criar pedido
        var pedido = new Pedido
        {
            ClienteId = dto.ClienteId,
            DataPedido = DateTime.UtcNow,
            Status = StatusPedido.Pendente,
            ValorTotal = valorTotal,
            Observacoes = dto.Observacoes,
            Itens = itens
        };

        var pedidoCriado = await _repository.CreateAsync(pedido);

        // 4. Reservar estoque
        var estoqueReservado = await _produtoClient.ReservarEstoqueAsync(validacaoRequest);
        if (!estoqueReservado)
        {
            pedidoCriado.Status = StatusPedido.Cancelado;
            await _repository.UpdateAsync(pedidoCriado);
            throw new InvalidOperationException("Não foi possível reservar o estoque");
        }

        // 5. Processar pagamento
        try
        {
            var pagamentoRequest = new ProcessarPagamentoRequest
            {
                PedidoId = pedidoCriado.Id,
                Valor = valorTotal,
                TipoPagamento = dto.TipoPagamento
            };

            var pagamentoResponse = await _pagamentoClient.ProcessarPagamentoAsync(pagamentoRequest);

            if (pagamentoResponse.Status == StatusPagamento.Aprovado)
            {
                pedidoCriado.Status = StatusPedido.Confirmado;
            }
            else
            {
                pedidoCriado.Status = StatusPedido.Cancelado;
                _logger.LogWarning($"Pagamento recusado para pedido {pedidoCriado.Id}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Erro ao processar pagamento do pedido {pedidoCriado.Id}");
            pedidoCriado.Status = StatusPedido.Cancelado;
        }

        await _repository.UpdateAsync(pedidoCriado);

        // 6. Retornar DTO
        return new PedidoDto
        {
            Id = pedidoCriado.Id,
            ClienteId = pedidoCriado.ClienteId,
            DataPedido = pedidoCriado.DataPedido,
            Status = pedidoCriado.Status,
            ValorTotal = pedidoCriado.ValorTotal,
            Observacoes = pedidoCriado.Observacoes,
            Itens = pedidoCriado.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = produtosValidados.First(p => p.ProdutoId == i.ProdutoId).Nome,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }

    public async Task<PedidoDto?> GetByIdAsync(int id)
    {
        var pedido = await _repository.GetByIdAsync(id);
        if (pedido == null) return null;

        // Buscar nomes dos produtos
        var produtosIds = pedido.Itens.Select(i => i.ProdutoId).ToList();
        var validacaoRequest = new ValidacaoEstoqueRequest
        {
            Itens = produtosIds.Select(id => new ItemValidacao { ProdutoId = id, Quantidade = 1 }).ToList()
        };

        List<ProdutoDisponibilidadeDto> produtos;
        try
        {
            produtos = await _produtoClient.ValidarEstoqueAsync(validacaoRequest);
        }
        catch
        {
            produtos = new List<ProdutoDisponibilidadeDto>();
        }

        return new PedidoDto
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            DataPedido = pedido.DataPedido,
            Status = pedido.Status,
            ValorTotal = pedido.ValorTotal,
            Observacoes = pedido.Observacoes,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = produtos.FirstOrDefault(p => p.ProdutoId == i.ProdutoId)?.Nome ?? "Produto não encontrado",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }

    public async Task<IEnumerable<PedidoDto>> GetAllAsync()
    {
        var pedidos = await _repository.GetAllAsync();
        return pedidos.Select(p => new PedidoDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            DataPedido = p.DataPedido,
            Status = p.Status,
            ValorTotal = p.ValorTotal,
            Observacoes = p.Observacoes,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = $"Produto {i.ProdutoId}",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        });
    }

    public async Task<IEnumerable<PedidoDto>> GetByClienteIdAsync(int clienteId)
    {
        var pedidos = await _repository.GetByClienteIdAsync(clienteId);
        return pedidos.Select(p => new PedidoDto
        {
            Id = p.Id,
            ClienteId = p.ClienteId,
            DataPedido = p.DataPedido,
            Status = p.Status,
            ValorTotal = p.ValorTotal,
            Observacoes = p.Observacoes,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = $"Produto {i.ProdutoId}",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        });
    }
}
