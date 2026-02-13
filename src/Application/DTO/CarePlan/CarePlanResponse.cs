using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.CarePlan
{
    public record CarePlanResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public string InvestigationDetails { get; set; }
        public int FacilityId { get; set; }
        public List<Care> CareDetails { get; set; }
        public List<PreOp> PreOpRequirements { get; set; }
        //public CareScheduleResponse? CareSchedule { get; set; }
        //public ForecastChargesResponse? ForecastCharges { get; set; }
    }
}
