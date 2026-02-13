using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Authenticate
{
    public record SetPasswordRequest : IAuditableRequest
    {
        public string? NewPassword { get; set; }

    }
}
