using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Naava.Core.Entities
{
    public class AppointmentSlots : AuditableEntity
    {
        public string SlotName { get; set; }
        public string SlotType { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateOnly SlotDate { get; set; }
        public AppointmentStatusEnum Status { get; set; }
        public Guid DoctorId { get; set; }//or UserId
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
        public virtual ICollection<FirmAppointment> FirmAppointments { get; set; }
        public virtual ICollection<VoluntaryAppointment> VoluntaryAppointments { get; set; }
        public virtual ICollection<ScheduleSurgery> ScheduleSurgeries { get; set; }
        public virtual ICollection<SlotAndFirmAppointment> SlotAndFirmAppointment { get; set; }
    }
}
