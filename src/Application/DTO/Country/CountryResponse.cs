using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Country
{
    public record CountryResponse : AuditableResponse
    {
        public string Name { get; set; }
    }
}
