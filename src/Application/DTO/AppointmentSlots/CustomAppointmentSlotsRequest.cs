using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.AppointmentSlots
{
    public record CustomAppointmentSlotsRequest : AuditableRequest
    {
        public string SlotName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Duration { get; set; }
        public DayOfWeek[]? DaysOfWeek { get; set; }
        public Guid DoctorId { get; set; }
        public int LocationId { get; set; }
        public string SlotType { get; set; }
        public AppointmentStatusEnum Status { get; set; }
    }
}
