using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreOpActivity
{
    public record PreOpActivityResponse : AuditableResponse
    {
        public string? shortName { get; set; }
        public string longName { get; set; }
    }
}
