using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.AppointmentSlots
{
    public record AppointmentSlotsResponse : AuditableResponse
    {
        public string SlotName { get; set; }
        public string SlotType { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public DateOnly SlotDate { get; set; }
        public AppointmentStatusEnum Status { get; set; }
        public Guid DoctorId { get; set; }
        public int LocationId { get; set; }

    }
}
