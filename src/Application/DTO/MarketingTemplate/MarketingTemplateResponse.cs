using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.MarketingTemplate
{
    public record MarketingTemplateResponse : AuditableResponse
    {
        public string? name { get; set; }
        public string? shortname { get; set; }
        public string? description { get; set; }
        public MarketingTemplateInfo? templatedetails { get; set; }
        public string? templateBody { get; set; }

    }

}
