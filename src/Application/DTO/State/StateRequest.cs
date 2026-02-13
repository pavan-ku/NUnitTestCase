using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.State
{
    public record StateRequest : AuditableRequest
    {
        public string Name { get; set; }
    }
}
