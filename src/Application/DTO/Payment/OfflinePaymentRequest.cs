using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.Payment
{
    public record OfflinePaymentRequest : IAuditableRequest
    {
        public List<ReceivePaymentInfo>? ReceivePaymentInfo { get; set; }
        public string? Amount { get; set; }
        public PaymentModeEnum? PaymentMode { get; set; }
        public bool IsPartial { get; set; }
        public OfflineTransactionInfo? TransactionInfo { get; set; }
    }

}
