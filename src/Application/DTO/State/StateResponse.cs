using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.State
{
    public record StateResponse : AuditableResponse
    {
        public string Name { get; set; }

    }
}
