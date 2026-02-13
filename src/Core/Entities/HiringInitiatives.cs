using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class HiringInitiatives : AuditableEntity
    {
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string TemplateDetails { get; set; }
        public int JobId { get; set; }
        public virtual Job Job { get; set; }

    }
}
