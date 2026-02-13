using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.NotesCategory
{
    public record NotesCategoryResponse : AuditableResponse
    {
        public string Name { get; set; }
        public string UserType { get; set; }
    }
}
