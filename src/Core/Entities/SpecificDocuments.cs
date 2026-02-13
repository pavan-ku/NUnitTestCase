using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SpecificDocuments : AuditableEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Document { get; set; }
        public bool IsSignatureNeeded { get; set; }
        public virtual ICollection<RoleSpecificDocuments> RoleSpecificDocuments { get; set; }
    }
}
