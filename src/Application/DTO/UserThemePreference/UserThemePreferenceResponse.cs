using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.UserThemePreference
{
    public record UserThemePreferenceResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public List<ThemeProperty> PreferedTheme { get; set; }
        public UserResponse User { get; set; }



    }
}
