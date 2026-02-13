using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.EmailSmsTemplate
{
    public record EmailSmsTemplateRequest : AuditableRequest
    {
        public TemplateEnum TypeTemplate { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string VersionNumber { get; set; }
        public DateTime EffectiveStartDate { get; set; }
        public DateTime EffectiveEndDate { get; set; }
        public EmailTemplateInfo TemplateDetails { get; set; }
    }
    public record EmailTemplateInfo
    {
        public string Template { get; set; }
        public List<KeyValuePair<string, string>> MappedValues { get; set; }
    }
}
