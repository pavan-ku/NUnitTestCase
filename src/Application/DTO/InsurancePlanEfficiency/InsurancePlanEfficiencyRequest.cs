using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InsurancePlanEfficiency
{
    public record InsurancePlanEfficiencyRequest : AuditableRequest
    {
        public int InsuranceBasicDetailId { get; set; }
        public int InsurancePlanId { get; set; }
        public bool IsInsurancePlanAvailable { get; set; }
    }
}
