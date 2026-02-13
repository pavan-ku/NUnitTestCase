
using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EmployeeDetail;

namespace Naava.Application.DTO.TimeOff
{
    public record TimeOffResponse : AuditableResponse
    {
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public TimeOnly startTime { get; set; }
        public TimeOnly endTime { get; set; }
        public string Status { get; set; }
        public string? Comments { get; set; }
        public string EmployeeId { get; set; }
        public EmployeeDetailResponse detailResponse { get; set; }
    }
}
