using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class InterviewDetails : AuditableEntity
    {
        public int HiringInitiativeId { get; set; }
        public int JobId { get; set; }
        public string JobClass { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public double Experience { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly Time { get; set; }
        public string Interviewer { get; set; }
        public string Status { get; set; }
        public string SelectionStatus { get; set; }
        public string Notes { get; set; }
    }
}
