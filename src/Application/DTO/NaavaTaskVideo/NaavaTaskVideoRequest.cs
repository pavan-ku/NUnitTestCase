using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.NaavaTaskVideo
{
    public record NaavaTaskVideoRequest : AuditableRequest
    {
        public int NaavaTaskId { get; set; }
        public int VideoId { get; set; }
    }
}
