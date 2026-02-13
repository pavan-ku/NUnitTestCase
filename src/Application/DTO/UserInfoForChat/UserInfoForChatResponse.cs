
namespace Naava.Application.DTO.UserInfoForChat
{
    public record UserInfoForChatResponse
    {
        public Guid UserId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
    }
}
