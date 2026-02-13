using Naava.Core.Entities.BaseEntity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class NaavaTask : AuditableEntity
    {
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [StringLength(3000)]
        public string Resources { get; set; }
        public DateTime DueDate { get; set; }
        [DefaultValue(false)]
        public bool isCompleted { get; set; }
        public virtual ICollection<TaskForRole> TaskForRole { get; set; }
        public virtual ICollection<NaavaTaskVideo> NaavaTaskVideo { get; set; }
        public virtual InitiateTrainig InitiateTrainig { get; set; }

    }
}
