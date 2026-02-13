using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RPPayment
{
    public record RPPaymentRequest : AuditableRequest
    {
        public int ReceivePaymentId { get; set; }
        public int PaymentId { get; set; }
        public bool IsPartial { get; set; }
        public double Amount { get; set; }
    }
}
