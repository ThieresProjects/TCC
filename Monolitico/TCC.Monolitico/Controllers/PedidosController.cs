using Microsoft.AspNetCore.Mvc;
using SistemaPedidos.Monolitico.Application.DTOs;
using SistemaPedidos.Monolitico.Application.Services;

namespace SistemaPedidos.Monolitico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _pedidoService;

        public PedidosController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<ActionResult<PedidoResponseDto>> CriarPedido([FromBody] CriarPedidoDto dto)
        {
            try
            {
                var resultado = await _pedidoService.CriarPedidoAsync(dto);
                return CreatedAtAction(nameof(ObterPedido), new { id = resultado.Id }, resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoResponseDto>>> ListarPedidos([FromQuery] int? clienteId)
        {
            var pedidos = (await _pedidoService.ListarPedidosAsync(clienteId)).Take(100);
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoResponseDto>> ObterPedido(int id)
        {
            var pedido = await _pedidoService.ObterPedidoAsync(id);
            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }
    }
}
