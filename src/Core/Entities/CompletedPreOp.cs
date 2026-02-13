using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class CompletedPreOp : AuditableEntity
    {
        public int PreopId { get; set; }
        public PreOpActivityInsurerCarePlan PreOpActivityInsurerCarePlan { get; set; }
        public bool IsCompleted { get; set; }
    }
}
