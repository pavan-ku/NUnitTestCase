using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.BusinessStates
{
    public record BusinessStatesResponse : AuditableResponse
    {
        public string Name { get; set; }

    }
}
