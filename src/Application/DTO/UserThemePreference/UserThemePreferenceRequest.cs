using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserThemePreference
{
    public record UserThemePreferenceRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public List<ThemeProperty> PreferedTheme { get; set; }

    }

    public record ThemeProperty
    {
        public string ThemeName { get; set; }
        public string Name { get; set; }
        public string PrimaryColor { get; set; }
        public string AccentColor { get; set; }
        public string WarnColor { get; set; }
        public bool isActive { get; set; }
    }
}
