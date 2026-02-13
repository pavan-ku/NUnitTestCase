using Naava.Application.DTO.Address;
using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserAddress
{
    public record UserAddressResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public int AddressId { get; set; }
        public AddressResponse Address { get; set; }
    }
}
