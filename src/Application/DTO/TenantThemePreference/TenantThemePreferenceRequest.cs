using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantThemePreference
{
    public record TenantThemePreferenceRequest : AuditableRequest
    {
        public Guid TenantId { get; set; }
        public List<TenantThemeProperty> PreferedTheme { get; set; }

    }

    public record TenantThemeProperty
    {
        public string ThemeName { get; set; }
        public string Name { get; set; }
        public string PrimaryColor { get; set; }
        public string AccentColor { get; set; }
        public string WarnColor { get; set; }
        public bool isActive { get; set; }

    }
}
