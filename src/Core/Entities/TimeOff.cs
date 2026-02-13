
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class TimeOff : AuditableEntity
    {
        public string EmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Status { get; set; }
        public string? Comments { get; set; }
    }
}
