using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PerformanceReview : AuditableEntity
    {
        public string Review { get; set; }
        public string OverAllNotes { get; set; }
        public int PerformanceGrade { get; set; }
        public string EmployeeId { get; set; }
        public int GoalsForRoleId { get; set; }
        public virtual GoalsForRole GoalsForRole { get; set; }
    }
}
