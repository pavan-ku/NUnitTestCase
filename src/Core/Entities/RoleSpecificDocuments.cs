using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class RoleSpecificDocuments : AuditableEntity
    {
        public int SpecificDocumentId { get; set; }
        public virtual SpecificDocuments SpecificDocument { get; set; }
        public Guid RoleId { get; set; }
    }
}
