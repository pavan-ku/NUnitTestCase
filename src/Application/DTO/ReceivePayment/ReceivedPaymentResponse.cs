using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.ReceiveInvoicePayment;
using Naava.Application.DTO.RPPayment;
using Naava.Application.DTO.SuperBill;
using Naava.Application.DTO.SupplementaryProductMaster;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.DTO.ReceivePayment
{
    public record ReceivedPaymentResponse : AuditableResponse
    {
        public string CustomerName { get; set; }
        public PaymentReasonEnum PaymentReason { get; set; }
        public double Amount { get; set; }
        public int? chequeNumber { get; set; }
        public ReceivePaymentStatus PaymentStatus { get; set; }
        public DateTime DueDate { get; set; }
        public Guid UserId { get; set; }
        public double? Units { get; set; }
        public int? ServicePricingDbId { get; set; }
        public virtual ServicePricingDb ServicePricingDb { get; set; }
        public int? SuperBillId { get; set; }
        public virtual SuperBillReceivePaymentResponse SuperBill { get; set; }
        public double? Total { get; set; }
        public double? PaidAmount { get; set; }
        public double? Balance { get; set; }
        public int? SupplementaryProductMasterId { get; set; }
        public virtual SupplementaryProductMasterResponse Products { get; set; }
        public ICollection<ReceiveInvoicePaymentResponse> ReceiveInvoicePayments { get; set; }
        public virtual ICollection<RPPaymentResponse> RPPayments { get; set; }

    }
}
