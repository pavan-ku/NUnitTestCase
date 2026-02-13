using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.BusinessStates
{
    public record BusinessStatesRequest : AuditableRequest
    {
        public string Name { get; set; }

    }
}
