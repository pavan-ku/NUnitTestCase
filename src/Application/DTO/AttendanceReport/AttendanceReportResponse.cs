using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.PunchClock;

namespace Naava.Application.DTO.AttendanceReport
{
    public record AttendanceReportResponse : AuditableResponse
    {
        public string AtendanceStatus { get; set; }
        public string TotalHours { get; set; }
        public string ExcessShortFallTime { get; set; }
        public DateTime ClockIn { get; set; }
        public DateTime ClockOut { get; set; }
        public List<PunchClockResponse> PunchClock { get; set; }
    }
}
