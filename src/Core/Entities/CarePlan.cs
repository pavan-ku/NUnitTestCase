using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class CarePlan : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string InvestigationDetails { get; set; }
        public int FacilityId { get; set; }
        public string CareDetails { get; set; }
        public string PreOpRequirements { get; set; }
        public virtual ICollection<CareSchedule> CareSchedules { get; set; }
        public virtual ICollection<ForecastCharges> ForecastCharges { get; set; }
        // public virtual ICollection<ScheduleSurgery> ScheduleSurgeries { get; set; }
    }
}
