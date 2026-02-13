using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SlotAndFirmAppointment : AuditableEntity
    {
        public int AppointmentSlotsId { get; set; }
        public virtual AppointmentSlots AppointmentSlots { get; set; }
        public int FirmAppointmentId { get; set; }
        public virtual FirmAppointment FirmAppointment { get; set; }
    }
}
