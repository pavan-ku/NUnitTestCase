using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class PreOpActivityInsurerCarePlan : AuditableEntity
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public ICollection<CompletedPreOp> CompletedPreOps { get; set; }
    }
}
