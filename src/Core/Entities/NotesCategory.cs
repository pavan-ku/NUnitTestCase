using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class NotesCategory : AuditableEntity
    {
        public String? Name { get; set; }
        public virtual ICollection<OwnerNotes> OwnerNotes { get; set; }
    }
}
