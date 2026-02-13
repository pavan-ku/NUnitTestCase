using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreOpActivityInsurerCarePlan
{
    public record PreOpActivityInsurerCarePlanResponse : AuditableResponse
    {
        public string name { get; set; }
        public DateTime date { get; set; }
    }
}
