using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class InsurancePlanEfficiency : AuditableEntity
    {
        public int InsuranceBasicDetailId { get; set; }
        public virtual InsuranceBasicDetail InsuranceBasicDetail { get; set; }
        public int InsurancePlanId { get; set; }
        public virtual InsurancePlan InsurancePlan { get; set; }
        public bool IsInsurancePlanAvailable { get; set; }

    }
}
