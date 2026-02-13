using Naava.Core.Entities.BaseEntity;
namespace Naava.Core.Entities
{
    public class MarketingCampaign : AuditableEntity
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TemplateId { get; set; } //Need to add relation with template tables

    }
}
