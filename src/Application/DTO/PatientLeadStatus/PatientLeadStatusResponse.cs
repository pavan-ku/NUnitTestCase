using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.PatientLeadStatus
{
    public record PatientLeadStatusResponse : AuditableResponse
    {
        public PatientLeadStatusEnum Status { get; set; }
        public Guid UserId { get; set; }
        public PatientLeadUserResponse User { get; set; }
    }
}
