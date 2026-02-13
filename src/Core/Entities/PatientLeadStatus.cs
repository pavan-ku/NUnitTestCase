using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;

namespace Naava.Core.Entities
{
    public class PatientLeadStatus : AuditableEntity
    {
        public PatientLeadStatusEnum Status { get; set; }
        public Guid UserId { get; set; }
        // public virtual ApplicationUser User { get; set; }
    }
}
