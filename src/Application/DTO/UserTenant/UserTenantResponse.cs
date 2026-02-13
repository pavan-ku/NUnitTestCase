using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.UserTenant
{
    public record UserTenantResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public virtual UserResponse User { get; set; }
    }
}
