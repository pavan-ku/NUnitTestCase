namespace Naava.Application.DTO.UserIntake
{
    public record UserInformationResponse
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}
