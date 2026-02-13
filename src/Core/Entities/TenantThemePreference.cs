using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;


namespace Naava.Core.Entities
{
    public class TenantThemePreference : AuditableEntity
    {
        public Guid TenantId { get; set; }
        public virtual Tenant? Tenant { get; set; }
        [StringLength(3000)]
        public string? PreferedTheme { get; set; }

    }
}
