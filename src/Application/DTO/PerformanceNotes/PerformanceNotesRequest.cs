using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PerformanceNotes
{
    public record PerformanceNotesRequest : AuditableRequest
    {
        public int SetGoalId { get; set; }
        public string Note { get; set; }
    }
}
