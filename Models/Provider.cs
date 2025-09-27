using System.ComponentModel.DataAnnotations;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// A healthcare provider that can serve requests.  Providers
    /// advertise their services (type) and geographic location (geo).
    /// </summary>
    public class Provider
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? Geo { get; set; }
        public float Rating { get; set; }
        public ICollection<Request>? Requests { get; set; }
    }
}