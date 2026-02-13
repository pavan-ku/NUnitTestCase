using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.NotesCategory;

namespace Naava.Application.DTO.OwnerNotes
{
    public record OwnerNotesResponse : AuditableResponse
    {
        public string Content { get; set; }
        public int CategoryId { get; set; }
        public virtual NotesCategoryResponse NotesCategory { get; set; }
        public Guid UserId { get; set; }
    }
}
