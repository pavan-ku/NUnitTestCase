using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ChangeShift : AuditableEntity
    {
        public Guid UserId { get; set; }
        public int ShiftId { get; set; }
        public virtual Shift Shift { get; set; }
        public DateTime? StartDate { get; set; }
    }
}
