using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ClosureNotes : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string? ProceduralCode { get; set; }
        public string? Notes { get; set; }
        public bool? IsChecked { get; set; }
        public string? CancelationReason { get; set; }
        public double? CancelationFee { get; set; }
    }

}
