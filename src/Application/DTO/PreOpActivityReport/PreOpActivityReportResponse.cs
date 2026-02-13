using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreOpActivityReport
{
    public record PreOpActivityReportResponse : AuditableResponse
    {
        public int Open { get; set; }
        public int Delayed { get; set; }
    }
}
