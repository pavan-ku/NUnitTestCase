using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SpecificDocuments
{
    public record SpecificDocumentsRequest : AuditableRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Document { get; set; }
        public bool IsSignatureNeeded { get; set; }

        public Guid? RoleId { get; set; }
    }
}
