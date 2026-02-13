using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.PatientLeadStatus
{
    public record PatientLeadStatusRequest : AuditableRequest
    {
        public PatientLeadStatusEnum Status { get; set; }
        public Guid UserId { get; set; }
    }
}
