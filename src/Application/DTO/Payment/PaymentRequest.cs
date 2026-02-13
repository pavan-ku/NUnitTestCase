using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.Payment
{
    public record PaymentRequest : IAuditableRequest
    {
        public List<ReceivePaymentInfo>? ReceivePaymentInfo { get; set; }
        public string? Amount { get; set; }
        public PaymentModeEnum? PaymentMode { get; set; }
        public bool IsPartial { get; set; }

    }

    public record ReceivePaymentInfo
    {
        public int ReceivePaymentId { get; set; }
        public double Amount { get; set; }
        public bool IsPartial { get; set; }

    }
}
