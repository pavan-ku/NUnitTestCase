using Naava.Application.DTO.Auditable;
using System.ComponentModel;

namespace Naava.Application.DTO.AcknowledgeDocuments
{
    public record AcknowledgeDocumentsRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string? SpecificDocuments { get; set; }
        [DefaultValue(false)]
        public bool? IsChecked { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
