using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.SignDocuments
{
    public record SignDocumentsRequest : AuditableRequest
    {
        public string Signature { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
        public string IpAddress { get; set; }
    }
}
