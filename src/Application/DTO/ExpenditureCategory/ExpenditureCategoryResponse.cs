using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ExpenditureCategory
{
    public record ExpenditureCategoryResponse : AuditableResponse
    {
        public string category { get; set; }
        public string? description { get; set; }
        public string? accountingCode { get; set; }
    }
}
