using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Address
{
    public record AddressResponse : AuditableResponse
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Zip { get; set; }
        public int? StateId { get; set; }
        public Guid UserId { get; set; }
    }
}
