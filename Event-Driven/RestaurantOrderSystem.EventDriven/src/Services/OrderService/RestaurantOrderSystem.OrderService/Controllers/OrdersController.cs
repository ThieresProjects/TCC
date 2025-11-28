// ============================================================
// src/Services/OrderService/Controllers/OrdersController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Common.Events;
using RestaurantOrderSystem.Common.Messaging;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly IEventBus _eventBus;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        RestaurantDbContext context,
        IEventBus eventBus,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _eventBus = eventBus;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate)
            .Take(100)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound();

        return order;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderRequest request)
    {
        var correlationId = Guid.NewGuid().ToString();

        try
        {
            // Validar cliente
            var customer = await _context.Customers.FindAsync(request.CustomerId);
            if (customer == null)
                return BadRequest("Cliente não encontrado");

            // Buscar produtos
            var productIds = request.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // Validar produtos
            foreach (var item in request.Items)
            {
                if (!products.ContainsKey(item.ProductId))
                    return BadRequest($"Produto {item.ProductId} não encontrado");
            }

            // Criar pedido
            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Notes = request.Notes ?? string.Empty,
                Items = new List<OrderItem>()
            };

            // Simular processamento de pagamento
            var random = new Random();
            var sucesso = random.Next(100) >= 30; // 70% de sucesso

            if (sucesso)
            {
                order.Status = OrderStatus.Confirmed;
            }
            else
            {
                order.Status = OrderStatus.Cancelled;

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
            foreach (var item in request.Items)
            {
                var product = products[item.ProductId];
                var subtotal = product.Price * item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    Subtotal = subtotal
                });

                total += subtotal;

            }

            order.TotalAmount = total;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order {order.Id} created");

            // Publicar evento para reservar estoque
            await _eventBus.PublishAsync(new StockReservationRequestedEvent
            {
                OrderId = order.Id,
                Items = request.Items.Select(i => new StockItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList(),
                RequestedAt = DateTime.UtcNow,
                CorrelationId = correlationId
            });

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, "Erro ao criar pedido");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return NotFound();

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
            return BadRequest("Pedido não pode ser cancelado");

        order.Status = OrderStatus.Cancelled;
        await _context.SaveChangesAsync();

        await _eventBus.PublishAsync(new OrderCancelledEvent
        {
            OrderId = order.Id,
            Reason = "Cancelled by user",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid().ToString()
        });

        return NoContent();
    }
}

public class CreateOrderRequest
{
    public int CustomerId { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
    public string? Notes { get; set; }
}

public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}