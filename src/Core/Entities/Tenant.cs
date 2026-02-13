using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Tenant : IAuditableEntity
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
        public string Database { get; set; }
        public string ConnectionString { get; set; }

        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public virtual ICollection<TenantBasicDetail>? TenantBasicDetails { get; set; }
        public virtual ICollection<UserTenant>? UserTenants { get; set; }
        public virtual TenantThemePreference? TenantThemePreference { get; set; }
        public virtual TenantPaymentNEmailDetails? TenantPaymentNEmailDetails { get; set; }
    }
}
