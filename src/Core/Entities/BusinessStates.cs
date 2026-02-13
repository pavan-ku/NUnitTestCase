
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class BusinessStates : AuditableEntity
    {
        public string Name { get; set; }
        public virtual ICollection<BusinessAddress> Addresses { get; set; }
    }
}
