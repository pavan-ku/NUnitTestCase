using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.AccumulatedLeave
{
    public record AccumulatedLeaveResponse : AuditableResponse
    {
        public string EmployeeId { get; set; }
        public string TotalAccumulatedAttendance { get; set; }
        public decimal? TotalAccumulatedTimeOff { get; set; }
        public decimal? UtilizedTimeOff { get; set; }
    }
}
