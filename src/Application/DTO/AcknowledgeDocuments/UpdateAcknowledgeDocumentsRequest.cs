using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.AcknowledgeDocuments
{
    public record UpdateAcknowledgeDocumentsRequest : AuditableRequest
    {
        public bool? IsChecked { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
