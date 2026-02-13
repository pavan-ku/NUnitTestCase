using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ReceiveInvoicePayment
{
    public record ReceiveInvoicePaymentRequest : AuditableRequest
    {
        public int ReceivePaymentId { get; set; }
        public int InvoicePaymentId { get; set; }
        public int? SuperBillId { get; set; }

    }
}
