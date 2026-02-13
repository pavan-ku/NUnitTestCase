using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantPaymentNEmailDetails
{
    public record TenantEmailDetailsRequest : AuditableRequest
    {
        public Guid TenantId { get; set; }
        public string? MerchantId { get; set; }
        public string? UserId { get; set; }
        public string? Pin { get; set; }
        public string? VendorId { get; set; }
    }
}
