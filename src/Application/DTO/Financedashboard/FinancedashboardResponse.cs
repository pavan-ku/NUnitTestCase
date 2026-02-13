using Naava.Application.DTO.DailyTransactions;

namespace Naava.Application.DTO.Financedashboard
{
    public record FinancedashboardResponse
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal ProfitAmount { get; set; }
        public string ProfitOrLoss { get; set; }
        public decimal LossAmount { get; set; }
        public List<DailyTransactionsResponse> DailyTransactions { get; set; }


    }
}
