using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.IncomeCategories
{
    public record IncomeCategoriesRequest : AuditableRequest
    {
        public string Category { get; set; }
        public string? AccountingCode { get; set; }
        public string? Description { get; set; }
    }
}
