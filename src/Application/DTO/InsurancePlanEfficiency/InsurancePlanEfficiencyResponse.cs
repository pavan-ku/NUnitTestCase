using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.InsuranceBasicDetail;
using Naava.Application.DTO.InsurancePlan;

namespace Naava.Application.DTO.InsurancePlanEfficiency
{
    public record InsurancePlanEfficiencyResponse : AuditableResponse
    {
        public int InsuranceBasicDetailId { get; set; }
        public virtual InsuranceBasicDetailResponse InsuranceBasicDetail { get; set; }
        public int InsurancePlanId { get; set; }
        public virtual InsurancePlanResponse InsurancePlan { get; set; }
        public bool IsInsurancePlanAvailable { get; set; }
    }
}
