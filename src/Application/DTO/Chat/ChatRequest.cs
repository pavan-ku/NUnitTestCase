

using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Message;

namespace Naava.Application.DTO.Chat
{
    public record ChatRequest : IAuditableRequest
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid User1 { get; set; }
        public Guid User2 { get; set; }
        public virtual IList<MessageRequest>? Messages { get; set; }
    }
}
