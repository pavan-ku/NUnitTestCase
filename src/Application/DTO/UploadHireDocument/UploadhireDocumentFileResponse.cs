using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UploadHireDocument
{
    public record UploadHireDocumentFileResponse : AuditableResponse
    {
        public Guid userId { get; set; }
        public List<CretificateFileDetails>? HireDocuments { get; set; }
        public bool? finalCheck { get; set; }
        public string? finalComment { get; set; }
    }
}
