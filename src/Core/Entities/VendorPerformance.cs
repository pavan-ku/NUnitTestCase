using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class VendorPerformance : AuditableEntity
    {
        public string SelectYear { get; set; }
        public double Rating { get; set; }
        public string Comments { get; set; }
        public int VendorsId { get; set; }
        public virtual Vendors vendors { get; set; }



    }
}
