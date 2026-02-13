using Naava.Core.Entities;

namespace Naava.Application.DTO.Message
{
    public record MessageResponse
    {
        public Guid SenderId { get; set; }
        public string SenderName { get; set; }
        public Guid ToId { get; set; }
        public string MessageContent { get; set; }
        public MessageType MessageType { get; set; }
        public bool IsRead { get; set; }
        public DateOnly? Date { get; set; }
        public TimeOnly? Time { get; set; }
    }
}
