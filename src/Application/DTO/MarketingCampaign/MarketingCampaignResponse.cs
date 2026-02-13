using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.MarketingCampaign
{
    public record MarketingCampaignResponse : AuditableResponse
    {
        public string name { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public int templateId { get; set; }
    }
}
