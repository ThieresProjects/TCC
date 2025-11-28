// =============================================================
// src/Services/ProductService/Controllers/ProductsController.cs
// =============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly RestaurantDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(RestaurantDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products
            .Where(p => p.IsAvailable)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        return product;
    }

    [HttpGet("availability")]
    public async Task<ActionResult<Dictionary<int, bool>>> CheckAvailability(
        [FromQuery] int[] productIds)
    {
        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.StockQuantity > 0 && p.IsAvailable);

        return products;
    }

    [HttpPut("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return NotFound();

        product.StockQuantity = request.Quantity;
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Stock updated for Product {id}: {request.Quantity}");

        return NoContent();
    }
}

public class UpdateStockRequest
{
    public int Quantity { get; set; }
}
