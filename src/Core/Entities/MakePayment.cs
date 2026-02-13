using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class MakePayment : AuditableEntity
    {
        public string Amount { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }

    }
}
