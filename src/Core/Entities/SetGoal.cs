using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SetGoal : AuditableEntity
    {
        public string EmployeeId { get; set; }
        public string Status { get; set; }
        public int GoalsForRoleId { get; set; }
        public virtual GoalsForRole GoalsForRole { get; set; }
        public string Frequency { get; set; }
        public int GoalValue { get; set; }
        public DateTime DueDate { get; set; }
        public virtual ICollection<PerformanceNotes> PerformanceNotes { get; set; }
    }
}
