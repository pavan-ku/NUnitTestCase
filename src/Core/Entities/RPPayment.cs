using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class RPPayment : AuditableEntity
    {
        public int ReceivePaymentId { get; set; }
        public virtual ReceivePayment? ReceivePayment { get; set; }
        public int PaymentId { get; set; }
        public virtual Payment? Payment { get; set; }
        public bool IsPartial { get; set; }

        public double Amount { get; set; }
    }
}
