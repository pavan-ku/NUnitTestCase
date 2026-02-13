using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantBasicDetails
{
    public record ContactRequest : AuditableRequest
    {
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string primaryContact { get; set; }
        public string designation { get; set; }
    }
}
