using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class UserThemePreference : AuditableEntity
    {
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        public string PreferedTheme { get; set; }
    }
}
