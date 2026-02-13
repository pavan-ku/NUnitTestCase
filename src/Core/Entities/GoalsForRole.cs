using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class GoalsForRole : AuditableEntity
    {
        public string GoalDescription { get; set; }
        public DateTime EffectiveStartDate { get; set; }
        public DateTime EffectiveEndDate { get; set; }
        public Guid RoleId { get; set; }
        public virtual ICollection<SetGoal> SetGoal { get; set; }
    }
}