using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.OwnerNotes
{
    public record OwnerNotesRequest : AuditableRequest
    {
        public string Content { get; set; }
        public int CategoryId { get; set; }
        public Guid UserId { get; set; }
    }
}
