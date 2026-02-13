using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class OwnerNotes : AuditableEntity
    {

        public string Content { get; set; }
        public int? CategoryId { get; set; }
        public virtual NotesCategory NotesCategory { get; set; }
        public Guid UserId { get; set; }
    }
}
