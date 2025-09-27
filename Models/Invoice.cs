using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Represents an invoice issued for a request.  It stores the
    /// total amount and the split between beneficiary and
    /// directorate shares.  Each invoice may contain multiple items.
    /// </summary>
    public class Invoice
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? RequestId { get; set; }
        [ForeignKey(nameof(RequestId))]
        public Request? Request { get; set; }
        public decimal Amount { get; set; }
        public decimal BeneficiaryShare { get; set; }
        public decimal DirectorateShare { get; set; }
        public string Status { get; set; } = "PENDING";
        public ICollection<InvoiceItem>? Items { get; set; }
    }
}