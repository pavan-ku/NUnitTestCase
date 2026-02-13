using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BusinessAddress;

namespace Naava.Application.DTO.Location
{
    public record LocationRequest : AuditableRequest
    {
        public string LocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Phone { get; set; }
        public virtual BusinessAddressRequest Address { get; set; }
    }
}
