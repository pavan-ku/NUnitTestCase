using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class DailyTransactions : AuditableEntity
    {
        public DateTime Date { get; set; }
        public TypeTranasaction CategoriesType { get; set; }
        public string Categories { get; set; }
        public string SubCategories { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string ToWhom { get; set; }

    }
    public enum TypeTranasaction
    {
        Income = 1,
        Expense = 2
    }
}
