using Naava.Application.DTO.Auditable;
using System.ComponentModel.DataAnnotations;

namespace Naava.Application.DTO.AttachNotes
{
    public record AttachNotesRequest : AuditableRequest
    {
        [StringLength(250)]
        public string? Notes { get; set; }
    }
}
