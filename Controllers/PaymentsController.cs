using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// Manage payments against invoices.  This controller exposes
    /// endpoints to list payments by invoice and record new payments.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("by-invoice/{invoiceId}")]
        public async Task<IActionResult> GetByInvoice(Guid invoiceId)
        {
            var payments = await _context.Payments
                .Where(p => p.InvoiceId == invoiceId)
                .ToListAsync();
            return Ok(payments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Payment model)
        {
            _context.Payments.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }
    }
}