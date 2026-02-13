using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SpecificDocuments
{
    public record SpecificDocumentsResponse : AuditableResponse
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Document { get; set; }
        public bool IsSignatureNeeded { get; set; }

    }
}
