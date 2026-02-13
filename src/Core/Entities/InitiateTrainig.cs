using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class InitiateTrainig : AuditableEntity
    {
        public string EmployeeId { get; set; }
        public int TaskId { get; set; }
        public virtual NaavaTask NaavaTask { get; set; }
        public string Status { get; set; }
        public bool IsInitiated { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CompletedDate { get; set; }
    }
}
