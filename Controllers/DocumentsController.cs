using Microsoft.AspNetCore.Mvc;
using HealthServicesApi.Data;
using HealthServicesApi.Models;

namespace HealthServicesApi.Controllers
{
    /// <summary>
    /// Handles file uploads associated with requests.  Uploaded files
    /// are saved to a local directory under the application's root.
    /// In a real deployment, you should integrate with a secure
    /// object storage service and serve files through a CDN.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        /// <summary>
        /// Upload a document for a given request.  The file must be
        /// submitted as multipart/form-data.  Supported types are
        /// limited to PDF, JPG, JPEG and PNG and must not exceed 10MB.
        /// </summary>
        [HttpPost("{requestId}")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> UploadDocument(Guid requestId, [FromForm] IFormFile file)
        {
            var request = await _context.Requests.FindAsync(requestId);
            if (request == null)
            {
                return NotFound();
            }

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                return BadRequest("Unsupported file type.");
            }

            var uploads = Path.Combine(_env.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploads, fileName);
            using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                Id = Guid.NewGuid(),
                RequestId = requestId,
                Type = file.ContentType,
                Url = $"/uploads/{fileName}"
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return Ok(document);
        }
    }
}