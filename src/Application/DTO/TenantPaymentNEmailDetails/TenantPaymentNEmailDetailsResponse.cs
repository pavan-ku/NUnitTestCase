using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.TenantPaymentNEmailDetails
{
    public record TenantPaymentNEmailDetailsResponse : AuditableResponse
    {
        public Guid TenantId { get; set; }
        public PaymentGatewayDetails? PaymentGatewayDetails { get; set; }
        public EmailDetails? EmailDetails { get; set; }
    }
}
