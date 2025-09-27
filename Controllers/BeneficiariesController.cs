using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// CRUD operations for beneficiaries.  Only a subset of the
    /// available actions are implemented here.  In a production
    /// system, role-based access control would be enforced at this
    /// layer.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BeneficiariesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BeneficiariesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var beneficiaries = await _context.Beneficiaries.ToListAsync();
            return Ok(beneficiaries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null) return NotFound();
            return Ok(beneficiary);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Beneficiary model)
        {
            // In a real implementation, validation and linking to
            // Identity user would occur here.
            _context.Beneficiaries.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }
    }
}