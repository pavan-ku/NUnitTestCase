using Naava.Core.Entities;

namespace Naava.Application.DTO.User
{
    public record UpdateUserProfile
    {
        public Guid UserId { get; set; }
        public FileRequestDto? ProfileImage { get; set; }
    }
}
