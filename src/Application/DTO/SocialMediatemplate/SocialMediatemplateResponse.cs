using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SocialMediatemplate
{
    public record SocialMediatemplateResponse : AuditableResponse
    {
        public SocialTemplateEnum typeofTemplate { get; set; }
        public string shortName { get; set; }
        public string description { get; set; }
        public SocailMediaTemplateInfo templateDetails { get; set; }
    }
}
