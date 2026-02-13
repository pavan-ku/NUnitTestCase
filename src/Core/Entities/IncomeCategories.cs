using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class IncomeCategories : AuditableEntity
    {
        public string Category { get; set; }
        public string? AccountingCode { get; set; }
        public string? Description { get; set; }


    }
}
