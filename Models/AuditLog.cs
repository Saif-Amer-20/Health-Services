using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// A record of an action taken in the system for auditing
    /// purposes.  Each log entry indicates what action occurred,
    /// who performed it and when.  Logs can optionally be tied to
    /// a request.
    /// </summary>
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? RequestId { get; set; }
        [ForeignKey(nameof(RequestId))]
        public Request? Request { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Actor { get; set; } = string.Empty;
        public DateTime At { get; set; } = DateTime.UtcNow;
    }
}