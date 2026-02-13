using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ScheduleSurgery : AuditableEntity
    {
        public Guid PatientId { get; set; }
        public Guid ExpertId { get; set; }
        public int PracticeId { get; set; }
        public string EmailId { get; set; }
        public DateTime Date { get; set; }
        public TimeOnly Time { get; set; }
        public TimeOnly LengthOfProcedure { get; set; }
        public int CarePlanId { get; set; }
        public virtual CarePlan CarePlan { get; set; }
        public int AppointmentSlotsId { get; set; }
        public virtual AppointmentSlots AppointmentSlots { get; set; }

    }
}
