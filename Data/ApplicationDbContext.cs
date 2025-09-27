using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HealthServicesApi.Models;

namespace HealthServicesApi.Data
{
    /// <summary>
    /// The application's primary EF Core database context.  It derives
    /// from IdentityDbContext to incorporate ASP.NET Core Identity
    /// tables for user and role management.  Each DbSet corresponds
    /// to an entity defined in the SRS document.  Relationships can
    /// be further customised in OnModelCreating.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Provider> Providers => Set<Provider>();
        public DbSet<Request> Requests => Set<Request>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Additional configuration can be placed here.  For example,
            // you can define composite keys, relationships, or
            // constraints that go beyond the default EF Core conventions.
        }
    }
}