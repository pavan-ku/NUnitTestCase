using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.AcknowledgeDocuments
{
    public record AcknowledgeDocumentsResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string SpecificDocuments { get; set; }
        public bool? IsChecked { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
