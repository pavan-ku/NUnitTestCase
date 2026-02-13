using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Shift
{
    public record ShiftResponse : AuditableResponse
    {
        public string shiftLabel { get; set; }
        public TimeOnly arrivalTime { get; set; }
        public TimeOnly exitTime { get; set; }
        public TimeOnly lunchBreakStartTime { get; set; }
        public TimeOnly lunchBreakEndTime { get; set; }
    }
}
