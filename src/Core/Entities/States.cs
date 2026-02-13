
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class States : AuditableEntity
    {
        public string Name { get; set; }
        public virtual ICollection<Address> Addresses { get; set; }
    }
}
