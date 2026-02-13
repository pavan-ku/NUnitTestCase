using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.PreOpActivity
{
    public record PreOpActivityRequest : AuditableRequest
    {
        public string? ShortName { get; set; }
        public string LongName { get; set; }
    }
}
