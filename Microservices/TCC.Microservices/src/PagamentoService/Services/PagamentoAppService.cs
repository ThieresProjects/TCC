using PagamentoService.Interfaces;
using PagamentoService.Models;
using Shared.DTOs;
using Shared.Enums;

namespace PagamentoService.Services;

public class PagamentoAppService
{
    private readonly IPagamentoRepository _repository;
    private readonly Random _random = new();

    public PagamentoAppService(IPagamentoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request)
    {
        // Simula 30% de taxa de falha para testes
        var falha = _random.Next(100) < 30;

        var pagamento = new Pagamento
        {
            PedidoId = request.PedidoId,
            Valor = request.Valor,
            Tipo = request.TipoPagamento,
            Status = falha ? StatusPagamento.Recusado : StatusPagamento.Aprovado,
            DataPagamento = DateTime.UtcNow,
            MensagemErro = falha ? "Pagamento recusado pela operadora" : null
        };

        var criado = await _repository.CreateAsync(pagamento);

        return new ProcessarPagamentoResponse
        {
            PagamentoId = criado.Id,
            Status = criado.Status,
            Mensagem = criado.Status == StatusPagamento.Aprovado 
                ? "Pagamento processado com sucesso" 
                : criado.MensagemErro ?? "Erro ao processar pagamento"
        };
    }

    public async Task<Pagamento?> GetByPedidoIdAsync(int pedidoId)
    {
        return await _repository.GetByPedidoIdAsync(pedidoId);
    }
}
