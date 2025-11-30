// ============================================================
// src/Services/PagamentoService/Controllers/PagamentosController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PagamentoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagamentosController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public PagamentosController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pagamento>>> GetPagamentos()
    {
        return await _context.Pagamentos
            .Include(p => p.Pedido)
            .OrderByDescending(p => p.DataPagamento)
            .Take(50)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pagamento>> GetPagamento(int id)
    {
        var Pagamento = await _context.Pagamentos
            .Include(p => p.Pedido)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (Pagamento == null)
            return NotFound();

        return Pagamento;
    }

    [HttpGet("Pedido/{PedidoId}")]
    public async Task<ActionResult<Pagamento>> GetPagamentoByPedido(int PedidoId)
    {
        var Pagamento = await _context.Pagamentos
            .Include(p => p.Pedido)
            .FirstOrDefaultAsync(p => p.PedidoId == PedidoId);

        if (Pagamento == null)
            return NotFound();

        return Pagamento;
    }
}