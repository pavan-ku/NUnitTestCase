using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Country
{
    public record CountryRequest : AuditableRequest
    {
        public string Name { get; set; }
    }
}
