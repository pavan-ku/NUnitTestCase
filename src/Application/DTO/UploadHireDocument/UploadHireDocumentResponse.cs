using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UploadHireDocument
{
    public record UploadHireDocumentResponse : AuditableResponse
    {
        public Guid userId { get; set; }
        public string? HireDocuments { get; set; }
        public bool? finalCheck { get; set; }
        public string? finalComment { get; set; }
    }
}
