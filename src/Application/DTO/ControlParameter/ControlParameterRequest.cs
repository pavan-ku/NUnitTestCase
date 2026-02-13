using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ControlParameter
{
    public record ControlParameterRequest : AuditableRequest
    {
        public string Parameter { get; set; }
        public string Value { get; set; }
    }
}
