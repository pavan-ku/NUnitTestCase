using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.DTO.UploadHireDocument
{
    public record UploadHireDocumentRequest : AuditableRequest
    {
        public Guid userId { get; set; }
        public List<CertificateDetails> HireDocuments { get; set; }
        public bool finalCheck { get; set; }
        public string? finalComment { get; set; }
    }

    public record CertificateDetails
    {
        public string? Name { get; set; }

        public FileRequestDto? File { get; set; }

        public bool IsChecked { get; set; }
        public CertificateDetailsStatusEnum Status { get; set; }
        public string? Comment { get; set; }

    }
    public record CretificateFileDetails
    {
        public string? Name { get; set; }
        public FileTypeEnum? Type { get; set; }
        public string? Format { get; set; }
        public string? Url { get; set; }
        public string Content { get; set; }
        public bool IsChecked { get; set; }
        public CertificateDetailsStatusEnum Status { get; set; }
        public string? Comment { get; set; }
    }
}
