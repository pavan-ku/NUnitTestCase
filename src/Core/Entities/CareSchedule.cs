using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class CareSchedule : AuditableEntity
    {
        public string MedicalProcedure { get; set; }
        public DateTime Date { get; set; }
        public Guid UserId { get; set; }
        public int CarePlanId { get; set; }
        public virtual CarePlan CarePlan { get; set; }
    }
}
