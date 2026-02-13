using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Stages
{
    public record StageResponse : AuditableResponse
    {
        public string? StageTitle { get; set; }
        public string? Description { get; set; }
        public string? StageCode { get; set; }
    }
}
