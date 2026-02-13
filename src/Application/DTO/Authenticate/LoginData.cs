using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.UserTenant;

namespace Naava.Application.DTO.Authenticate
{
    public record LoginData : IAuditableRequest
    {
        public string? Token { get; set; }
        public bool IsChangePassword { get; set; }
        public virtual ICollection<UserTenantResponse>? UserTenantResponses { get; set; }
    }
}
