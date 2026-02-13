using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class TenantPaymentNEmailDetails : AuditableEntity
    {
        public Guid TenantId { get; set; }

        [StringLength(3000)]
        public string PaymentGatewayDetails { get; set; }
        [StringLength(3000)]
        public string EmailDetails { get; set; }
        public virtual Tenant? Tenant { get; set; }
    }

    public record PaymentGatewayDetails
    {
        [StringLength(50)]
        public string? MerchantId { get; set; }
        [StringLength(50)]
        public string? UserId { get; set; }
        [StringLength(100)]
        public string? Pin { get; set; }
        [StringLength(50)]
        public string? VendorId { get; set; }
        public string? Url { get; set; }

    }

    public record EmailDetails
    {
        public string Mail { get; set; }
        public string DisplayName { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
    }
}
