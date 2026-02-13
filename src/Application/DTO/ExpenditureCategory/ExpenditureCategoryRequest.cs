using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.ExpenditureCategory
{
    public record ExpenditureCategoryRequest : AuditableRequest
    {
        public string Category { get; set; }
        public string? Description { get; set; }
        public string? AccountingCode { get; set; }

    }
}
