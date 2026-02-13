using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreOpActivityInsurerCarePlan
{
    public record PreOpActivityInsurerCarePlanRequest : AuditableRequest
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
    }
}
