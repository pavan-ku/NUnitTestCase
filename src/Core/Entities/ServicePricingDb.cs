using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ServicePricingDb : AuditableEntity
    {
        public string Type { get; set; }
        public string Label { get; set; }
        public string? ShortLabel { get; set; }
        public string CPTCode { get; set; }
        public string GroupCode { get; set; }
        public string Stages { get; set; }
        public string? Description { get; set; }
        public string PaymentType { get; set; }
        public string AmountToBeCharged { get; set; }
        public string BilledAmount { get; set; }
        public string CancellationCharge { get; set; }
        public string ChargeType { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public virtual ICollection<ReceivePayment> ReceivePayments { get; set; }

    }
}
