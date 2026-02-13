namespace Naava.Application.DTO.RevenueReport
{
    public record RevenueDetailsReportResponse
    {
        public string ModeOfPayment { get; set; }
        public decimal Amount { get; set; }
    }
}
