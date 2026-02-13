using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.SlotAndFirmAppointment
{
    public record SlotAndFirmAppointmentRequest : AuditableRequest
    {
        public int AppointmentSlotsId { get; set; }
        public int FirmAppointmentId { get; set; }
    }
}
