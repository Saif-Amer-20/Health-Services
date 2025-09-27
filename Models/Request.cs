using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Represents a beneficiary's request for a health service.  It
    /// links to both the beneficiary and the provider.  The request
    /// lifecycle is governed by the state machine described in the
    /// SRS document.
    /// </summary>
    public class Request
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? BeneficiaryId { get; set; }
        [ForeignKey(nameof(BeneficiaryId))]
        public Beneficiary? Beneficiary { get; set; }
        public Guid? ProviderId { get; set; }
        [ForeignKey(nameof(ProviderId))]
        public Provider? Provider { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public string Status { get; set; } = "PENDING_REVIEW";
        public string? QrCode { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Document>? Documents { get; set; }
        public ICollection<MedicalRecord>? MedicalRecords { get; set; }
        public ICollection<Invoice>? Invoices { get; set; }
    }
}