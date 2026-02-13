using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.AppointmentSlots
{
    public record AppointmentSlotsUpdateForVARequest : AuditableRequest
    {
        public Guid TenantId { get; set; }
        public Guid DoctorId { get; set; }
    }
}
