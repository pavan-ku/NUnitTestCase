using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.BusinessAddress
{
    public record BusinessAddressResponse : AuditableResponse
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public int StateId { get; set; }
    }
}
