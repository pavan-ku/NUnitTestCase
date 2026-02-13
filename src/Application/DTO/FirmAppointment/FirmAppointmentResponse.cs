using Naava.Application.DTO.AppointmentSlots;
using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.FirmAppointment
{
    public record FirmAppointmentResponse : AuditableResponse
    {
        public int AppointmentSlotsId { get; set; }
        public Guid PateintId { get; set; }//user as pateint
        public string AppointmentReason { get; set; }
        public string Status { get; set; }
        public TimeOnly ConsultationStatTime { get; set; }
        public TimeOnly ConsultationEndTime { get; set; }
        public string? ConsultationNotes { get; set; }
        public bool? IsMetMedExpert { get; set; }
        public AppointmentSlotsResponse AppointmentSlots { get; set; }
    }
}
