using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RoleSpecificDocument
{
    public record RoleSpecificDocumentRequest : AuditableRequest
    {
        public Guid RoleId { get; set; }
        public int SpecificDocumentId { get; set; }
    }
}
