using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class CancellationCharges : AuditableEntity
    {
        public string typeOfCharge { get; set; }
        public decimal sevenDaysBefore { get; set; }
        public decimal fifteenDaysBefore { get; set; }
        public decimal thirtyDaysBefore { get; set; }
    }
}
