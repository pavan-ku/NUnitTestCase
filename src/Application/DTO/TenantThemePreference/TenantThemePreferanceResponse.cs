using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantThemePreference
{
    public record TenantThemePreferanceResponse : AuditableResponse
    {
        public Guid TenantId { get; set; }
        public List<TenantThemeProperty> PreferedTheme { get; set; }

    }
}
