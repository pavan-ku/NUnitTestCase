using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.VideoCategory
{
    public record VideoCategoryRequest : AuditableRequest
    {
        public string Name { get; set; }
    }
}
