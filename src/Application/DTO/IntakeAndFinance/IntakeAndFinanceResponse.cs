using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.IntakeAndFinance
{
    public record IntakeAndFinanceResponse : AuditableResponse
    {
        public Guid LeadId { get; set; }
        public string LeadRelation { get; set; }
        public ChannelTypeEnum Channel { get; set; }
        public string CreationType { get; set; }
        public int CampaignId { get; set; }
        public string FinanceMode { get; set; }
        public string InsuranceStatus { get; set; }
        public bool IsFinance { get; set; }
        public Guid UserId { get; set; }
    }
}
