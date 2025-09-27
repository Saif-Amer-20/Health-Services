using System.ComponentModel.DataAnnotations;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Categories define discount rates and cost caps for beneficiaries.
    /// Each beneficiary belongs to at most one category which
    /// determines their discount when services are billed.
    /// </summary>
    public class Category
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Percentage discount applied to services for this category.
        /// </summary>
        public decimal DiscountRate { get; set; }

        /// <summary>
        /// Maximum amount the directorate will cover for this category.
        /// </summary>
        public decimal CostCap { get; set; }

        public ICollection<Beneficiary>? Beneficiaries { get; set; }
    }
}