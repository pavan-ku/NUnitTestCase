using Naava.Application.DTO.Auditable;
using System.ComponentModel.DataAnnotations;

namespace Naava.Application.DTO.AttachNotes
{
    public record AttachNotesResponse : AuditableResponse
    {
        [StringLength(250)]
        public string? Notes { get; set; }
    }
}
