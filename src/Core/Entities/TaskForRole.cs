using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class TaskForRole : AuditableEntity
    {
        public int TaskId { get; set; }
        public Guid RoleId { get; set; }
        public virtual NaavaTask Task { get; set; }
    }
}
