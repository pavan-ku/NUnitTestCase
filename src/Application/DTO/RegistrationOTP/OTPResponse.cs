namespace Naava.Application.DTO.RegistrationOTP
{
    public record OTPResponse
    {
        public string Email { get; set; }
        public string? Mobile { get; set; }
    }
}
