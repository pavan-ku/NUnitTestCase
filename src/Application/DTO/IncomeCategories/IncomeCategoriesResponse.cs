using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.IncomeCategories
{
    public record IncomeCategoriesResponse : AuditableResponse
    {
        public string Category { get; set; }
        public string? AccountingCode { get; set; }
        public string? Description { get; set; }
    }
}
