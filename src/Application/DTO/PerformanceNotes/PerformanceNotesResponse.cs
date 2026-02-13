using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PerformanceNotes
{
    public record PerformanceNotesResponse : AuditableResponse
    {
        public int SetGoalId { get; set; }
        public string Note { get; set; }
    }
}
