using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class AccumulatedLeave : AuditableEntity
    {
        public string EmployeeId { get; set; }
        public string TotalAccumulatedAttendance { get; set; }
        public decimal? TotalAccumulatedTimeOff { get; set; }
        public decimal? UtilizedTimeOff { get; set; }
    }
}
