using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.Payment;

namespace Naava.Application.DTO.RPPayment
{
    public record RPPaymentResponse : AuditableResponse
    {
        public int ReceivePaymentId { get; set; }
        public int PaymentId { get; set; }
        public virtual PaymentResponse? Payment { get; set; }
        public bool IsPartial { get; set; }
        public double Amount { get; set; }
    }
}
