using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class SuperBill : AuditableEntity
    {
        public Guid UserId { get; set; }
        public virtual ICollection<ReceivePayment> ReceivePayments { get; set; }
        public virtual ICollection<ReceiveInvoicePayment> ReceiveInvoicePayments { get; set; }
    }
}
