using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Video
{
    public record VideoFileResponse : AuditableResponse
    {
        public string name { get; set; }
        public string description { get; set; }
        public int categoryId { get; set; }
        public string VideoFiles { get; set; }
        public int SequenceNumber { get; set; }
        public string feature { get; set; }
        public DateTime createdDate { get; set; } = DateTime.UtcNow;
    }
}
