using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;

namespace Naava.Application.DTO.PunchClock
{
    public record PunchClockResponse : AuditableResponse
    {
        public DateTime clockIn { get; set; }
        public DateTime clockOut { get; set; }
        public string EmployeeId { get; set; }
        public virtual EmployeeDetailResponse EmployeeDetails { get; set; }
    }
}
