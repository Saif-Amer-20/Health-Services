using Microsoft.AspNetCore.Identity;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// Represents an authenticated user within the system.  ASP.NET
    /// Core Identity already provides many useful properties such as
    /// Email, PhoneNumber and security fields.  Additional domain
    /// information can be placed here if needed.
    /// </summary>
    public class AppUser : IdentityUser
    {
        /// <summary>
        /// Optional navigation to the beneficiary profile if this
        /// account belongs to a beneficiary.  Other roles (case
        /// officers, providers, admins) will have null here.
        /// </summary>
        public Beneficiary? BeneficiaryProfile { get; set; }
    }
}