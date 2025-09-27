using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// CRUD operations for healthcare providers.  Providers can be
    /// created and listed via these endpoints.  Additional
    /// functionality such as rating and assignment should be
    /// implemented in future iterations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProvidersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProvidersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var providers = await _context.Providers.ToListAsync();
            return Ok(providers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var provider = await _context.Providers.FindAsync(id);
            if (provider == null) return NotFound();
            return Ok(provider);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Provider model)
        {
            _context.Providers.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }
    }
}