using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ForecastCharges : AuditableEntity
    {
        public string Details { get; set; }
        public double? Insurance { get; set; }
        public double? SelfPay { get; set; }
        public double? Finance { get; set; }
        public Guid UserId { get; set; }
        public int CarePlanId { get; set; }
        public virtual CarePlan CarePlan { get; set; }
    }
}
