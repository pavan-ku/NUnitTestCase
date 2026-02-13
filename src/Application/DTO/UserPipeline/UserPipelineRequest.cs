using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.UserPipeline
{
    public record UserPipelineRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public int PipelineId { get; set; }
        public List<StageStatus> StageStatuses { get; set; }
    }
}
