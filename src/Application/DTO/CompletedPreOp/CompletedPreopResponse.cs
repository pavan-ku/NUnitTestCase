using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.PreOpActivityInsurerCarePlan;

namespace Naava.Application.DTO.CompletedPreOp
{
    public record CompletedPreopResponse : AuditableResponse
    {
        public int PreopId { get; set; }
        public bool IsCompleted { get; set; }
        public PreOpActivityInsurerCarePlanResponse PreOpActivityInsurerCarePlan { get; set; }
    }
}
