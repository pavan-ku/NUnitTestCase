using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class FirmAppointment : AuditableEntity
    {
        public int AppointmentSlotsId { get; set; }
        public virtual AppointmentSlots AppointmentSlots { get; set; }
        // public Guid DoctorId { get; set; }//means user as deititan or Doctor
        public Guid PateintId { get; set; }//user as pateint
        public TimeOnly? ConsultationStatTime { get; set; }
        public TimeOnly? ConsultationEndTime { get; set; }
        public string? ConsultationNotes { get; set; }
        public bool? IsMetMedExpert { get; set; }
        public string? AppointmentReason { get; set; }
        public string? Status { get; set; }
        public virtual ICollection<SlotAndFirmAppointment> SlotAndFirmAppointment { get; set; }
    }
}
