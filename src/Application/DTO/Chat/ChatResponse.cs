

using Naava.Application.DTO.Message;

namespace Naava.Application.DTO.Chat
{
    public record ChatResponse
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid User1 { get; set; }
        public Guid User2 { get; set; }
        public string With { get; set; }
        public virtual ICollection<MessageResponse> Messages { get; set; }
    }
}
