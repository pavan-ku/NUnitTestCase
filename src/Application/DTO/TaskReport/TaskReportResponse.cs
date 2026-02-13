using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TaskReport
{
    public record TaskReportResponse : AuditableResponse
    {
        public string EmployeeName { get; set; }
        public int Open { get; set; }
        public int Closed { get; set; }
        public int Delayed { get; set; }
    }
}
