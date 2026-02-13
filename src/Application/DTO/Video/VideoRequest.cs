
using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.Video
{
    public record VideoRequest : AuditableRequest
    {

        public string name { get; set; }
        public string description { get; set; }
        public int categoryId { get; set; }
        public List<FileRequestDto> VideoFiles { get; set; }
        public int SequenceNumber { get; set; }
        public string feature { get; set; }
        public DateTime createdDate { get; set; } = DateTime.UtcNow;
    }

}
