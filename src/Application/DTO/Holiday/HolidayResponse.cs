using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Holiday
{
    public record HolidayResponse : AuditableResponse
    {
        public int year { get; set; }
        public DateTime calenderDate { get; set; }
        public string? description { get; set; }
    }
}
