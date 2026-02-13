using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.MarketingCampaign
{
    public record MarketingCampaignRequest : AuditableRequest
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TemplateId { get; set; }
    }
}
