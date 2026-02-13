using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RegistrationOTP
{
    public record VerifyOTPRequest : IAuditableRequest
    {
        public OTPValueRequest? Email { get; set; }
        public OTPValueRequest? Mobile { get; set; }
    }

    public record OTPValueRequest
    {
        public string? Value { get; set; }
        public int OTP { get; set; }
    }
}
