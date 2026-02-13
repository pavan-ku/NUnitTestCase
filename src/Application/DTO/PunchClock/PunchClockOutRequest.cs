using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PunchClock
{
    public record PunchClockOutRequest : AuditableRequest
    {
        public DateTime? ClockOut { get; set; } = DateTime.UtcNow;
        public string EmployeeId { get; set; }
    }
}
