using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserAddress
{
    public record UserAddressRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public int AddressId { get; set; }

    }
}
