// ============================================================
// src/Services/PedidoService/Controllers/PedidosController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCC.EventDriven.Common.Events;
using TCC.EventDriven.Common.Messaging;
using TCC.EventDriven.Shared.Database;
using TCC.EventDriven.Shared.Database.Models;

namespace TCC.EventDriven.PedidoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly IEventBus _eventBus;
    private readonly ILogger<PedidoController> _logger;

    public PedidoController(
        RestaurantDbContext context,
        IEventBus eventBus,
        ILogger<PedidoController> logger)
    {
        _context = context;
        _eventBus = eventBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
    {
        return await _context.Pedidos
            .Include(o => o.Cliente)
            .Include(o => o.Itens)
            .ThenInclude(i => i.Produto)
            .Include(o => o.Pagamento)
            .OrderByDescending(o => o.DataPedido)
            .Take(100)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pedido>> GetPedido(int id)
    {
        var Pedido = await _context.Pedidos
            .Include(o => o.Cliente)
            .Include(o => o.Itens)
            .ThenInclude(i => i.Produto)
            .Include(o => o.Pagamento)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (Pedido == null)
            return NotFound();

        return Pedido;
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> CreatePedido(CreatePedidoRequest request)
    {
        var correlationId = Guid.NewGuid().ToString();

        try
        {
            // Validar cliente
            var Cliente = await _context.Clientes.FindAsync(request.ClienteId);
            if (Cliente == null)
                return BadRequest("Cliente não encontrado");

            // Buscar produtos
            var ProdutoIds = request.Itens.Select(i => i.ProdutoId).ToList();
            var Produtos = await _context.Produtos
                .Where(p => ProdutoIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // Validar produtos
            foreach (var item in request.Itens)
            {
                if (!Produtos.ContainsKey(item.ProdutoId))
                    return BadRequest($"Produto {item.ProdutoId} não encontrado");
            }

            // Criar pedido
            var Pedido = new Pedido
            {
                ClienteId = request.ClienteId,
                DataPedido = DateTime.UtcNow,
                Status = StatusPedido.Pendente,
                Observacoes = request.Observacoes ?? string.Empty,
                Itens = new List<ItemPedido>()
            };

            // Simular processamento de pagamento
            var random = new Random();
            var sucesso = random.Next(100) >= 30; // 70% de sucesso

            if (sucesso)
            {
                Pedido.Status = StatusPedido.Confirmado;
            }
            else
            {
                Pedido.Status = StatusPedido.Cancelado;

                // Reverter estoque
                //foreach (var item in pedido.Itens)
                //{
                //    var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId);
                //    if (produto != null)
                //    {
                //        produto.QuantidadeEstoque += item.Quantidade;
                //        await _produtoRepository.UpdateAsync(produto);
                //    }
                //}
            }

            decimal total = 0;
            foreach (var item in request.Itens)
            {
                var Produto = Produtos[item.ProdutoId];
                var subtotal = Produto.Preco * item.Quantidade;

                Pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = item.ProdutoId,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = Produto.Preco,
                    Subtotal = subtotal
                });

                total += subtotal;

            }

            Pedido.ValorTotal = total;

            _context.Pedidos.Add(Pedido);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Pedido {Pedido.Id} created");

            // Publicar evento para reservar estoque
            await _eventBus.PublishAsync(new StockReservationRequestedEvent
            {
                PedidoId = Pedido.Id,
                Itens = request.Itens.Select(i => new StockItemDto
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade
                }).ToList(),
                RequestedAt = DateTime.UtcNow,
                CorrelationId = correlationId
            });

            return CreatedAtAction(nameof(GetPedido), new { id = Pedido.Id }, Pedido);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Pedido");
            return StatusCode(500, "Erro ao criar pedido");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelPedido(int id)
    {
        var Pedido = await _context.Pedidos.FindAsync(id);
        if (Pedido == null)
            return NotFound();

        if (Pedido.Status != StatusPedido.Pendente && Pedido.Status != StatusPedido.Confirmado)
            return BadRequest("Pedido não pode ser cancelado");

        Pedido.Status = StatusPedido.Cancelado;
        await _context.SaveChangesAsync();

        await _eventBus.PublishAsync(new PedidoCancelledEvent
        {
            PedidoId = Pedido.Id,
            Reason = "Cancelled by user",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid().ToString()
        });

        return NoContent();
    }
}

public class CreatePedidoRequest
{
    public int ClienteId { get; set; }
    public List<CreatePedidoItemRequest> Itens { get; set; } = new();
    public string? Observacoes { get; set; }
}

public class CreatePedidoItemRequest
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}