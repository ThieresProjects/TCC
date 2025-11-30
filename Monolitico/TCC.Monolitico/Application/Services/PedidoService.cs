using SistemaPedidos.Monolitico.Application.DTOs;
using SistemaPedidos.Monolitico.Domain.Entities;
using SistemaPedidos.Monolitico.Domain.Enums;
using SistemaPedidos.Monolitico.Domain.Interfaces;

namespace SistemaPedidos.Monolitico.Application.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IClienteRepository _clienteRepository;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            IProdutoRepository produtoRepository,
            IClienteRepository clienteRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<PedidoResponseDto> CriarPedidoAsync(CriarPedidoDto dto)
        {
            // Validar cliente
            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
            if (cliente == null)
                throw new Exception("Cliente não encontrado");

            // Validar produtos e estoque
            var pedido = new Pedido
            {
                ClienteId = dto.ClienteId,
                DataPedido = DateTime.Now,
                Status = StatusPedido.Pendente,
                Observacoes = dto.Observacoes ?? string.Empty,
                Itens = new List<ItemPedido>()
            };

            decimal valorTotal = 0;

            foreach (var item in dto.Itens)
            {
                var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId);
                if (produto == null)
                    throw new Exception($"Produto {item.ProdutoId} não encontrado");

                if (!produto.Disponivel)
                    throw new Exception($"Produto {produto.Nome} não está disponível");

                if (produto.QuantidadeEstoque < item.Quantidade)
                    throw new Exception($"Estoque insuficiente para {produto.Nome}");

                var subtotal = produto.Preco * item.Quantidade;
                valorTotal += subtotal;

                pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = produto.Id,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = produto.Preco,
                    Subtotal = subtotal
                });

                // Atualizar estoque
                produto.QuantidadeEstoque -= item.Quantidade;
                await _produtoRepository.UpdateAsync(produto);
            }

            pedido.ValorTotal = valorTotal;

            // Processar pagamento
            var pagamento = new Pagamento
            {
                Valor = valorTotal,
                Tipo = dto.TipoPagamento,
                Status = StatusPagamento.Aguardando,
                DataPagamento = DateTime.Now
            };

            // Simular processamento de pagamento
            var random = new Random();
            var sucesso = random.Next(100) >= 30; // 70% de sucesso

            if (sucesso)
            {
                pagamento.Status = StatusPagamento.Aprovado;
                pedido.Status = StatusPedido.Confirmado;
            }
            else
            {
                pagamento.Status = StatusPagamento.Recusado;
                pedido.Status = StatusPedido.Cancelado;
                
                // Reverter estoque
                foreach (var item in pedido.Itens)
                {
                    var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId);
                    if (produto != null)
                    {
                        produto.QuantidadeEstoque += item.Quantidade;
                        await _produtoRepository.UpdateAsync(produto);
                    }
                }
            }

            pedido.Pagamento = pagamento;
            pedido.Cliente = cliente;

            Pedido pedidoCriado = new Pedido();
            try
            {

            pedidoCriado = await _pedidoRepository.AddAsync(pedido);
            }
            catch(Exception ex) { }
            // Salvar pedido

            // Retornar resposta
            var resultado = await _pedidoRepository.GetComDetalhesAsync(pedidoCriado?.Id ?? 0);
            return MapearParaDto(resultado!);
        }

        public async Task<IEnumerable<PedidoResponseDto>> ListarPedidosAsync(int? clienteId = null)
        {
            IEnumerable<Pedido> pedidos;

            if (clienteId.HasValue)
                pedidos = await _pedidoRepository.GetByClienteIdAsync(clienteId.Value);
            else
                pedidos = await _pedidoRepository.GetAllAsync();

            return pedidos.Select(MapearParaDto);
        }

        public async Task<PedidoResponseDto?> ObterPedidoAsync(int id)
        {
            var pedido = await _pedidoRepository.GetComDetalhesAsync(id);
            return pedido != null ? MapearParaDto(pedido) : null;
        }

        private PedidoResponseDto MapearParaDto(Pedido pedido)
        {
            return new PedidoResponseDto
            {
                Id = pedido.Id,
                ClienteId = pedido.ClienteId,
                ClienteNome = pedido.Cliente?.Nome ?? string.Empty,
                DataPedido = pedido.DataPedido,
                Status = pedido.Status,
                ValorTotal = pedido.ValorTotal,
                Itens = pedido.Itens.Select(i => new ItemPedidoResponseDto
                {
                    ProdutoId = i.ProdutoId,
                    ProdutoNome = i.Produto?.Nome ?? string.Empty,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList(),
                Pagamento = pedido.Pagamento != null ? new PagamentoResponseDto
                {
                    Id = pedido.Pagamento.Id,
                    Valor = pedido.Pagamento.Valor,
                    Tipo = pedido.Pagamento.Tipo,
                    Status = pedido.Pagamento.Status,
                    DataPagamento = pedido.Pagamento.DataPagamento
                } : null
            };
        }
    }
}
