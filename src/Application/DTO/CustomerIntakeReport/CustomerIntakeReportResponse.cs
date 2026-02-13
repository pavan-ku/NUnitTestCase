using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.IntakeAndFinance;

namespace Naava.Application.DTO.CustomerIntakeReport
{
    public record CustomerIntakeReportResponse : AuditableResponse
    {
        public int TotalCustomer { get; set; }
        public int ByEmail { get; set; }
        public int BySms { get; set; }
        public int ByWebsite { get; set; }
        public int ByCall { get; set; }
        public int ByPhysicianReferral { get; set; }
        public int IntakeAndFinanceId { get; set; }
        public IntakeAndFinanceResponse IntakeAndFinances { get; set; }

    }
}
