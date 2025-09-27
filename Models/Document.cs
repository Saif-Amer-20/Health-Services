using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthServicesApi.Models
{
    /// <summary>
    /// A document uploaded in the context of a request.  Documents
    /// represent identity papers, proofs or any attachments required
    /// during the request lifecycle.
    /// </summary>
    public class Document
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? RequestId { get; set; }
        [ForeignKey(nameof(RequestId))]
        public Request? Request { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}