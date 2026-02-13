using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Video;

namespace Naava.Application.DTO.VideoCategory
{
    public record VideoCategoryResponse : AuditableResponse
    {
        public string Name { get; set; }
        public List<VideoResponse> Videos { get; set; }
    }
}
