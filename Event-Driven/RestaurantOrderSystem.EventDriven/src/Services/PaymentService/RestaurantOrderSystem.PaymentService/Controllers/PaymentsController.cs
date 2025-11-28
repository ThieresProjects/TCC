// ============================================================
// src/Services/PaymentService/Controllers/PaymentsController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Shared.Database;
using RestaurantOrderSystem.Shared.Database.Models;

namespace RestaurantOrderSystem.PaymentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public PaymentsController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
    {
        return await _context.Payments
            .Include(p => p.Order)
            .OrderByDescending(p => p.PaymentDate)
            .Take(50)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Payment>> GetPayment(int id)
    {
        var payment = await _context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
            return NotFound();

        return payment;
    }

    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<Payment>> GetPaymentByOrder(int orderId)
    {
        var payment = await _context.Payments
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.OrderId == orderId);

        if (payment == null)
            return NotFound();

        return payment;
    }
}