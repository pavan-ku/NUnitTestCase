using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.NaavaTask;
using Naava.Application.DTO.Video;

namespace Naava.Application.DTO.NaavaTaskVideo
{
    public record NaavaTaskVideoResponse : AuditableResponse
    {
        public int NaavaTaskId { get; set; }
        public int VideoId { get; set; }
        public NaavaTaskResponse NaavaTask { get; set; }
        public VideoResponse Video { get; set; }
    }
}
