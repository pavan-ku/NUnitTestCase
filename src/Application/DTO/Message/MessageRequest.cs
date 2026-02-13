using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.Message
{
    public record MessageRequest : IAuditableRequest
    {
        public Guid SenderId { get; set; }
        public Guid ToId { get; set; }
        public string MessageContent { get; set; }
        public MessageType MessageType { get; set; }
        public bool IsRead { get; set; }
        public Guid ChatId { get; set; }
    }
}
