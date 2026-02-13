using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BusinessAddress;

namespace Naava.Application.DTO.Location
{
    public record LocationResponse : AuditableResponse
    {
        public string LocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Phone { get; set; }
        public virtual BusinessAddressResponse Address { get; set; }

    }
}
