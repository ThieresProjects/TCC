using Microsoft.AspNetCore.Mvc;
using ProdutoService.DTOs;
using ProdutoService.Services;
using Shared.DTOs;

namespace ProdutoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoAppService _service;

    public ProdutosController(ProdutoAppService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProdutoDto>>>> GetAll()
    {
        try
        {
            var produtos = await _service.GetAllAsync();
            return Ok(new ApiResponse<IEnumerable<ProdutoDto>>
            {
                Success = true,
                Data = produtos
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<ProdutoDto>>
            {
                Success = false,
                Message = "Erro ao recuperar produtos",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProdutoDto>>> GetById(int id)
    {
        try
        {
            var produto = await _service.GetByIdAsync(id);
            if (produto == null)
            {
                return NotFound(new ApiResponse<ProdutoDto>
                {
                    Success = false,
                    Message = "Produto não encontrado"
                });
            }

            return Ok(new ApiResponse<ProdutoDto>
            {
                Success = true,
                Data = produto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProdutoDto>
            {
                Success = false,
                Message = "Erro ao recuperar produto",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProdutoDto>>> Create([FromBody] CreateProdutoDto dto)
    {
        try
        {
            var produto = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = produto.Id },
                new ApiResponse<ProdutoDto>
                {
                    Success = true,
                    Data = produto,
                    Message = "Produto criado com sucesso"
                });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<ProdutoDto>
            {
                Success = false,
                Message = "Erro ao criar produto",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("validar-estoque")]
    public async Task<ActionResult<ApiResponse<List<ProdutoDisponibilidadeDto>>>> ValidarEstoque(
        [FromBody] ValidacaoEstoqueRequest request)
    {
        try
        {
            var resultado = await _service.ValidarDisponibilidadeAsync(request);
            return Ok(new ApiResponse<List<ProdutoDisponibilidadeDto>>
            {
                Success = true,
                Data = resultado
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<List<ProdutoDisponibilidadeDto>>
            {
                Success = false,
                Message = "Erro ao validar estoque",
                Errors = new List<string> { ex.Message }
            });
        }
    }

    [HttpPost("reservar-estoque")]
    public async Task<ActionResult<ApiResponse<bool>>> ReservarEstoque(
        [FromBody] ValidacaoEstoqueRequest request)
    {
        try
        {
            var sucesso = await _service.ReservarEstoqueAsync(request);
            if (!sucesso)
            {
                return BadRequest(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Não foi possível reservar o estoque"
                });
            }

            return Ok(new ApiResponse<bool>
            {
                Success = true,
                Data = true,
                Message = "Estoque reservado com sucesso"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool>
            {
                Success = false,
                Message = "Erro ao reservar estoque",
                Errors = new List<string> { ex.Message }
            });
        }
    }
}
