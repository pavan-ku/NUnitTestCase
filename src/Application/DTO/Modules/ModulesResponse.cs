using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Modules
{
    public record ModulesResponse : AuditableResponse
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
