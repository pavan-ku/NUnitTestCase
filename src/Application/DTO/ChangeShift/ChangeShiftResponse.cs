using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ChangeShift
{
    public record ChangeShiftResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public int ShiftId { get; set; }
        public DateTime? StartDate { get; set; }
    }
}
