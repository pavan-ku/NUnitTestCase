using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.DailyTransactions
{
    public record DailyTransactionsRequest : AuditableRequest
    {
        public DateTime Date { get; set; }
        public TypeTranasaction CategoriesType { get; set; }
        public string Categories { get; set; }
        public string SubCategories { get; set; }
        public string? SubCategories1 { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string ToWhom { get; set; }

    }
}
