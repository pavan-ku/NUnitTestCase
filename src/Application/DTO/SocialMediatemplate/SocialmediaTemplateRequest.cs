using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.SocialMediatemplate
{
    public record SocialmediaTemplateRequest : AuditableRequest
    {
        public SocialTemplateEnum TypeofTemplate { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public SocailMediaTemplateInfo TemplateDetails { get; set; }
    }
    public record SocailMediaTemplateInfo
    {
        public string Template { get; set; }
        public List<KeyValuePair<string, string>> MappedValues { get; set; }

    }
}
