using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PunchClock : AuditableEntity
    {
        public DateTime ClockIn { get; set; }
        public DateTime ClockOut { get; set; }
        public string EmployeeId { get; set; }
    }
}
