using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class ReceivePayment : AuditableEntity
    {
        [StringLength(50)]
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
        public virtual SuperBill SuperBill { get; set; }
        public double? Total { get; set; }
        [DefaultValue(0.0)]
        public double? PaidAmount { get; set; }
        public double? Balance { get; set; }
        public int? SupplementaryProductMasterId { get; set; }
        public virtual SupplementaryProductMaster Products { get; set; }
        public ICollection<ReceiveInvoicePayment> ReceiveInvoicePayments { get; set; }
        public virtual ICollection<RPPayment> RPPayments { get; set; }

    }
}
