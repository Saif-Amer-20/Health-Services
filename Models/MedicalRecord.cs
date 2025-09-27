using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// A medical report uploaded by a provider after delivering a
    /// service.  It is associated with a request and contains a
    /// summary and an optional link to a detailed report file.
    /// </summary>
    public class MedicalRecord
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? RequestId { get; set; }
        [ForeignKey(nameof(RequestId))]
        public Request? Request { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string? ReportUrl { get; set; }
    }
}