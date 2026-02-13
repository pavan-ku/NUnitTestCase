using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.GoalForRole;

namespace Naava.Application.DTO.PerformanceReview
{
    public record PerformanceReviewResponse : AuditableResponse
    {
        public List<ReviewClass> review { get; set; }
        public string overAllNotes { get; set; }
        public int performanceGrade { get; set; }
        public string EmployeeId { get; set; }
        public int GoalsForRoleId { get; set; }
        public virtual GoalsForRoleResponse GoalsForRole { get; set; }
    }
}
