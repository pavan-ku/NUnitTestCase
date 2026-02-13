using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.UserThemePreference
{
    public record UserThemeUpdateRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public List<ThemePropertyUpdate> PreferedTheme { get; set; }
    }
    public record ThemePropertyUpdate
    {
        public string Name { get; set; }
        public string PrimaryColor { get; set; }
        public string AccentColor { get; set; }
        public string WarnColor { get; set; }
        public bool isActive { get; set; }

    }
}
