using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PunchClock
{
    public record PunchClockInRequest : AuditableRequest
    {
        public DateTime ClockIn { get; set; } = DateTime.UtcNow;
        public string EmployeeId { get; set; }

    }
}
