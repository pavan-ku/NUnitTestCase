using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ClosureNotes
{
    public record ClosureNotesResponse : AuditableResponse
    {
        public Guid userId { get; set; }
        public string proceduralCode { get; set; }
        public string notes { get; set; }
        public bool isChecked { get; set; }
        public string? cancelationReason { get; set; }
        public double? cancelationFee { get; set; }
    }
}
