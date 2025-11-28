using Microsoft.AspNetCore.Mvc;
using PagamentoService.Services;
using Shared.DTOs;

namespace PagamentoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagamentosController : ControllerBase
{
    private readonly PagamentoAppService _service;

    public PagamentosController(PagamentoAppService service)
    {
        _service = service;
    }

    [HttpPost("processar")]
    public async Task<ActionResult<ApiResponse<ProcessarPagamentoResponse>>> Processar(
        [FromBody] ProcessarPagamentoRequest request)
    {
        try
        {
            var resultado = await _service.ProcessarPagamentoAsync(request);
            
            return Ok(new ApiResponse<ProcessarPagamentoResponse>
            {
                Success = resultado.Status == Shared.Enums.StatusPagamento.Aprovado,
                Data = resultado,
                Message = resultado.Mensagem
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProcessarPagamentoResponse>
            {
                Success = false,
                Message = "Erro ao processar pagamento",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("pedido/{pedidoId}")]
    public async Task<ActionResult<ApiResponse<object>>> GetByPedidoId(int pedidoId)
    {
        try
        {
            var pagamento = await _service.GetByPedidoIdAsync(pedidoId);
            if (pagamento == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Pagamento não encontrado"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = pagamento
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<object>
            {
                Success = false,
                Message = "Erro ao buscar pagamento",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
