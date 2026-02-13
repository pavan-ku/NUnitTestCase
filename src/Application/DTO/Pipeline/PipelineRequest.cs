using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Pipeline
{
    public record PipelineRequest : AuditableRequest
    {
        public string PipelineTitle { get; set; }
        public List<StagesList> AssociatedStages { get; set; }
    }
    public record StagesList
    {
        public int StageId { get; set; }
        public string? stageTitle { get; set; }
        public string? stageCode { get; set; }
    }
}
