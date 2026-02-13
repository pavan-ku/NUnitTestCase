using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Comorbidity
{
    public record ComorbidityRequest : AuditableRequest
    {
        public string name { get; set; }
    }
}
