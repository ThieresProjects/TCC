// =============================================================
// src/Services/ProdutoService/Controllers/ProdutosController.cs
// =============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.ProdutoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly ILogger<ProdutosController> _logger;

    public ProdutosController(RestaurantDbContext context, ILogger<ProdutosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
    {
        return await _context.Produtos
            .Where(p => p.Disponivel)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Produto>> GetProduto(int id)
    {
        var Produto = await _context.Produtos.FindAsync(id);

        if (Produto == null)
            return NotFound();

        return Produto;
    }

    [HttpGet("availability")]
    public async Task<ActionResult<Dictionary<int, bool>>> CheckAvailability(
        [FromQuery] int[] ProdutoIds)
    {
        var Produtos = await _context.Produtos
            .Where(p => ProdutoIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.QuantidadeEstoque > 0 && p.Disponivel);

        return Produtos;
    }

    [HttpPut("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var Produto = await _context.Produtos.FindAsync(id);
        if (Produto == null)
            return NotFound();

        Produto.QuantidadeEstoque = request.Quantidade;
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Stock updated for Produto {id}: {request.Quantidade}");

        return NoContent();
    }
}

public class UpdateStockRequest
{
    public int Quantidade { get; set; }
}
