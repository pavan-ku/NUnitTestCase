using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InsuranceEfficiencyReport
{
    public record InsuranceEfficiencyReportResponse : AuditableResponse
    {
        public int Total { get; set; }
        public int AddedToday { get; set; }
        public int Matched { get; set; }
    }
}
