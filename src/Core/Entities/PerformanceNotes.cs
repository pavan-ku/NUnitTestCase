using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PerformanceNotes : AuditableEntity
    {
        public int SetGoalId { get; set; }
        public virtual SetGoal SetGoal { get; set; }
        public string Note { get; set; }
    }
}
