

using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Authenticate
{
    public record ChangePasswordRequest : IAuditableRequest
    {
        public string? Email { get; set; }
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
        public Guid? TenantId { get; set; }

    }
}
