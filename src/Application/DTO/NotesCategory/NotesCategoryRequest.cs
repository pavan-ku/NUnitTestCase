using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.NotesCategory
{
    public record NotesCategoryRequest : AuditableRequest
    {
        public string Name { get; set; }
        public string UserType { get; set; }
    }
}
