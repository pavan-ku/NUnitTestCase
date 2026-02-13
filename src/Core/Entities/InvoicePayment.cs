using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class InvoicePayment : AuditableEntity
    {

        public Guid UserId { get; set; }
        public string Payment { get; set; }
        public double Balance { get; set; }
        public double ProvidedDiscount { get; set; }

        public ICollection<ReceiveInvoicePayment> ReceiveInvoicePayments { get; set; }



    }
}
