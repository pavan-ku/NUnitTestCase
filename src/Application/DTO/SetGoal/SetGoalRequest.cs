using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SetGoal
{
    public record SetGoalRequest : AuditableRequest
    {
        public string employeeId { get; set; }
        public string status { get; set; }
        public int GoalsForRoleId { get; set; }
        public string frequency { get; set; }
        public int goalValue { get; set; }
        public DateTime dueDate { get; set; }
    }
}
