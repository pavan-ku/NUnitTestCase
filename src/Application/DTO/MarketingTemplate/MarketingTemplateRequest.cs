using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.MarketingTemplate
{
    public record MarketingTemplateRequest : AuditableRequest
    {
        public string? name { get; set; }
        public string? shortname { get; set; }
        public string? description { get; set; }
        public MarketingTemplateInfo? templatedetails { get; set; }
        public string? TemplateBody { get; set; }

    }
    public record MarketingTemplateInfo
    {
        public string Template { get; set; }
        public List<KeyValuePair<string, string>> MappedValues { get; set; }
    }
}
