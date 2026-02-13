using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SignDocuments
{
    public record SignDocumentsResponse : AuditableResponse
    {
        public string Signature { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
        public string IpAddress { get; set; }
    }
}
