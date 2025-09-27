using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// A beneficiary is an end user of the health services system.
    /// They may have an associated national ID, a reference number and
    /// belong to a category which determines discount and cost
    /// ceilings.  The Beneficiary links back to the underlying user
    /// account via AppUserId.
    /// </summary>
    public class Beneficiary
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string NationalId { get; set; } = string.Empty;

        public string? RefNumber { get; set; }
        public string? CategoryId { get; set; }
        public decimal CostCap { get; set; }
        public string? AppUserId { get; set; }

        [ForeignKey(nameof(AppUserId))]
        public AppUser? User { get; set; }

        public ICollection<Request>? Requests { get; set; }
    }
}