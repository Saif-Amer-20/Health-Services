using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Individual line item on an invoice.  Each item describes a
    /// service or product delivered as part of the overall invoice.
    /// </summary>
    public class InvoiceItem
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? InvoiceId { get; set; }
        [ForeignKey(nameof(InvoiceId))]
        public Invoice? Invoice { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }
    }
}