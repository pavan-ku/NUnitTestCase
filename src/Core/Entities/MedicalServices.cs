using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class MedicalServiceEntity : AuditableEntity
    {
        public string ServiceName { get; set; }
        public string ShortLabel { get; set; }
        public string? Description { get; set; }
        public string Tier1 { get; set; }
        public double TierStandardPrice1 { get; set; }
        public double TierDiscountPrice1 { get; set; }
        public string Tier2 { get; set; }
        public double TierStandardPrice2 { get; set; }
        public double TierDiscountPrice2 { get; set; }
        public string Tier3 { get; set; }
        public double TierStandardPrice3 { get; set; }
        public double TierDiscountPrice3 { get; set; }
    }
}
