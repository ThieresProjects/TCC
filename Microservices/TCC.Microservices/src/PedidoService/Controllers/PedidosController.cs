using Microsoft.AspNetCore.Mvc;
using PedidoService.DTOs;
using PedidoService.Services;
using Shared.DTOs;

namespace PedidoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoAppService _service;

    public PedidosController(PedidoAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDto>>>> GetAll()
    {
        try
        {
            var pedidos = (await _service.GetAllAsync()).Take(100);
            return Ok(new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = true,
                Data = pedidos,
                Message = "Pedidos recuperados com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar pedidos",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PedidoDto>>> GetById(int id)
    {
        try
        {
            var pedido = await _service.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound(new ApiResponse<PedidoDto>
                {
                    Success = false,
                    Message = "Pedido não encontrado"
                });
            }

            return Ok(new ApiResponse<PedidoDto>
            {
                Success = true,
                Data = pedido
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = "Erro ao recuperar pedido",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDto>>>> GetByClienteId(int clienteId)
    {
        try
        {
            var pedidos = await _service.GetByClienteIdAsync(clienteId);
            return Ok(new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = true,
                Data = pedidos
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<PedidoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar pedidos do cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PedidoDto>>> Create([FromBody] CreatePedidoDto dto)
    {
        try
        {
            var pedido = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = pedido.Id },
                new ApiResponse<PedidoDto>
                {
                    Success = true,
                    Data = pedido,
                    Message = "Pedido criado com sucesso"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PedidoDto>
            {
                Success = false,
                Message = "Erro ao criar pedido",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
