namespace Naava.Application.DTO.Authentication
{
    public record JWTValidation
    {
        public int? userId { get; set; }
        public string errorMessage { get; set; }
    }
}
