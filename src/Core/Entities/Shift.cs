using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Shift : AuditableEntity
    {

        public string ShiftLabel { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public TimeOnly ExitTime { get; set; }
        public TimeOnly LunchBreakStartTime { get; set; }
        public TimeOnly LunchBreakEndTime { get; set; }
        public virtual ICollection<ChangeShift> ChangeShifts { get; set; }
    }
}
