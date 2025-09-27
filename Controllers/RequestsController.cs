using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// API endpoints for creating and viewing service requests.  These
    /// endpoints encapsulate only a small subset of the full
    /// functionality described in the SRS but provide a starting point
    /// for further development.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Requests
        [HttpGet]
        public async Task<IActionResult> GetRequests()
        {
            var requests = await _context.Requests
                .Include(r => r.Beneficiary)
                .Include(r => r.Provider)
                .ToListAsync();
            return Ok(requests);
        }

        // GET: api/Requests/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRequest(Guid id)
        {
            var request = await _context.Requests
                .Include(r => r.Beneficiary)
                .Include(r => r.Provider)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }
            return Ok(request);
        }

        // POST: api/Requests
        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] CreateRequestDto dto)
        {
            var request = new Request
            {
                Id = Guid.NewGuid(),
                BeneficiaryId = dto.BeneficiaryId,
                ProviderId = dto.ProviderId,
                ServiceType = dto.ServiceType,
                Status = "PENDING_REVIEW",
                // In a production system, generate an actual QR code and save it.
                QrCode = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.UtcNow
            };
            _context.Requests.Add(request);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                requestId = request.Id,
                status = request.Status,
                qrCode = request.QrCode
            });
        }

        /// <summary>
        /// DTO for creating a new request.  Consumers of the API can
        /// supply a beneficiaryId, providerId and serviceType to
        /// generate a new request record.
        /// </summary>
        public class CreateRequestDto
        {
            public Guid BeneficiaryId { get; set; }
            public Guid ProviderId { get; set; }
            public string ServiceType { get; set; } = string.Empty;
        }
    }
}