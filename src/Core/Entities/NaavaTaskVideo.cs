using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class NaavaTaskVideo : AuditableEntity
    {
        public int NaavaTaskId { get; set; }
        public virtual NaavaTask NaavaTask { get; set; }
        public int VideoId { get; set; }
        public virtual Video Video { get; set; }
    }
}
