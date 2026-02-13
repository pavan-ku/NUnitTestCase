using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RegistrationOTP
{
    public record OTPRequest : IAuditableRequest
    {
        public string? Email { get; set; }
        public string? Mobile { get; set; }
    }
}
