namespace Naava.Application.DTO.RegistrationOTP
{
    public record VerifyOTPResponse
    {
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public bool isEmailOtpValid { get; set; }
        public bool isMobileOtpValid { get; set; }
    }
}
