using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.SpecificDocuments;

namespace Naava.Application.DTO.RoleSpecificDocument
{
    public record RoleSpecificDocumentResponse : AuditableResponse
    {
        public Guid RoleId { get; set; }
        public int SpecificDocumentId { get; set; }
        public SpecificDocumentsResponse SpecificDocument { get; set; }
    }
}
