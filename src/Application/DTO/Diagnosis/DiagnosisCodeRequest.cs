using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Diagnosis
{
    public record DiagnosisCodeRequest : AuditableRequest
    {
        public string Code { get; set; }

    }
}
