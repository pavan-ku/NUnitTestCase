
using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Diagnosis
{
    public record DiagnosisCodeResponse : AuditableResponse
    {
        public string code { get; set; }

    }
}
