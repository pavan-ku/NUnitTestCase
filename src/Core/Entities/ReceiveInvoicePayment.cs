using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class ReceiveInvoicePayment : AuditableEntity
    {
        public int ReceivePaymentId { get; set; }
        public int InvoicePaymentId { get; set; }
        public virtual ReceivePayment ReceivePayment { get; set; }
        public virtual InvoicePayment InvoicePayment { get; set; }
        public int? SuperBillId { get; set; }
        public virtual SuperBill SuperBill { get; set; }
    }
}
