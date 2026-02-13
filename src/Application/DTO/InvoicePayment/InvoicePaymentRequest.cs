using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InvoicePayment
{
    public record InvoicePaymentRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public string Payment { get; set; }
        public double Balance { get; set; }
        public double ProvidedDiscount { get; set; }

    }

}
