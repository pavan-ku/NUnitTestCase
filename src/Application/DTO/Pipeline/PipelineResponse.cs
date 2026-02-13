using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Pipeline
{
    public record PipelineResponse : AuditableResponse
    {
        public string PipelineTitle { get; set; }
        public List<StagesList> AssociatedStages { get; set; }

    }
}
