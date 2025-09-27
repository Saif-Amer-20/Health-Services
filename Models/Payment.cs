using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Represents a payment made against an invoice.  Payments can
    /// come from beneficiaries or from the directorate depending on
    /// the share calculation.
    /// </summary>
    public class Payment
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? InvoiceId { get; set; }
        [ForeignKey(nameof(InvoiceId))]
        public Invoice? Invoice { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Payer { get; set; } = string.Empty;
    }
}