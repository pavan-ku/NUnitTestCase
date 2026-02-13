using Naava.Application.DTO.AppointmentSlots;
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.FirmAppointment;

namespace Naava.Application.DTO.SlotAndFirmAppointment
{
    public record SlotAndFirmAppointmentResponse : AuditableResponse
    {
        public int AppointmentSlotsId { get; set; }
        public virtual AppointmentSlotsResponse AppointmentSlots { get; set; }
        public int FirmAppointmentId { get; set; }
        public virtual FirmAppointmentResponse FirmAppointment { get; set; }
    }
}
