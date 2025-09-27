using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// Basic invoice management.  This controller allows you to list
    /// invoices by request and create new invoices.  Payment splits
    /// should be computed in a service layer, but are omitted here
    /// for brevity.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("by-request/{requestId}")]
        public async Task<IActionResult> GetByRequest(Guid requestId)
        {
            var invoices = await _context.Invoices
                .Where(i => i.RequestId == requestId)
                .Include(i => i.Items)
                .ToListAsync();
            return Ok(invoices);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Invoice model)
        {
            _context.Invoices.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }
    }
}