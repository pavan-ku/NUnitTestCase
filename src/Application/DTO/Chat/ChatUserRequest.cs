using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Chat
{
    public record ChatUserRequest : IAuditableRequest
    {
        public Guid UserId { get; set; }
    }
}
