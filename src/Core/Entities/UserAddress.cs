using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class UserAddress : AuditableEntity
    {
        public Guid UserId { get; set; }
        public int AddressId { get; set; }
        public virtual User User { get; set; }
        public virtual Address Address { get; set; }
    }
}
