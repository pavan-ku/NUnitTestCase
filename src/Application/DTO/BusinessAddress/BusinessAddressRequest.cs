using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.BusinessAddress
{
    public record BusinessAddressRequest : AuditableRequest
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public int StateId { get; set; }
    }
}
