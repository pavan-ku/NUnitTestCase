using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Comorbidity
{
    public record ComorbidityResponse : AuditableResponse
    {
        public string name { get; set; }
    }
}
