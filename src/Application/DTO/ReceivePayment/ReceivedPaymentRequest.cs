using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.ReceivePayment
{
    public record ReceivedPaymentRequest : AuditableRequest
    {
        public string? CustomerName { get; set; }

        public PaymentReasonEnum PaymentReason { get; set; }
        public double Amount { get; set; }
        public int? chequeNumber { get; set; }
        public ReceivePaymentStatus PaymentStatus { get; set; }
        public DateTime DueDate { get; set; }
        public double? Units { get; set; }

        public Guid UserId { get; set; }
        public int? ServicePricingDbId { get; set; }

        public int? SuperBillId { get; set; }
        public double Total { get; set; }
        public double? PaidAmount { get; set; }
        public double? Balance { get; set; }
        public int? SupplementaryProductMasterId { get; set; }


    }
}
