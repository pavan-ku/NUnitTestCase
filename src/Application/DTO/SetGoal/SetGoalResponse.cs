using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.GoalForRole;

namespace Naava.Application.DTO.SetGoal
{
    public record SetGoalResponse : AuditableResponse
    {
        public string employeeId { get; set; }
        public string status { get; set; }
        public int GoalsForRoleId { get; set; }
        public string frequency { get; set; }
        public int goalValue { get; set; }
        public DateTime dueDate { get; set; }
        public GoalsForRoleResponse GoalsForRole { get; set; }
        //  public PerformanceNotesResponse PerformanceNotes { get; set; }
    }
}
