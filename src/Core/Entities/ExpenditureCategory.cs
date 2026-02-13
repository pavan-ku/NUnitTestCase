using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class ExpenditureCategory : AuditableEntity
    {
        public string Category { get; set; }
        public string? Description { get; set; }
        public string? AccountingCode { get; set; }

    }
}
