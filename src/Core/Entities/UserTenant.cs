using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class UserTenant : AuditableEntity
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public virtual User User { get; set; }
        public virtual Tenant Tenant { get; set; }
    }
}
