using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserTenant
{
    public record UserTenantRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }

    }
}
