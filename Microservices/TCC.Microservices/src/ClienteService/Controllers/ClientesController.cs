using ClienteService.DTOs;
using ClienteService.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace ClienteService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteAppService _service;

    public ClientesController(ClienteAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ClienteDto>>>> GetAll()
    {
        try
        {
            var clientes = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<ClienteDto>>
            {
                Success = true,
                Data = clientes,
                Message = "Clientes recuperados com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<ClienteDto>>
            {
                Success = false,
                Message = "Erro ao recuperar clientes",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> GetById(int id)
    {
        try
        {
            var cliente = await _service.GetByIdAsync(id);
            if (cliente == null)
            {
                return NotFound(new ApiResponse<ClienteDto>
                {
                    Success = false,
                    Message = "Cliente não encontrado"
                });
            }

            return Ok(new ApiResponse<ClienteDto>
            {
                Success = true,
                Data = cliente
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = "Erro ao recuperar cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClienteDto>>> Create([FromBody] CreateClienteDto dto)
    {
        try
        {
            var cliente = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, 
                new ApiResponse<ClienteDto>
                {
                    Success = true,
                    Data = cliente,
                    Message = "Cliente criado com sucesso"
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ClienteDto>
            {
                Success = false,
                Message = "Erro ao criar cliente",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
