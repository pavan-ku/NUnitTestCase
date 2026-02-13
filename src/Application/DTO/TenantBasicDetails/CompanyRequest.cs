using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantBasicDetails
{
    public record CompanyRequest : AuditableRequest
    {
        public string companyName { get; set; }
        public string shortLable { get; set; }
        public string uniqueIdentifier { get; set; }
        public int tenantId { get; set; }
    }
}
