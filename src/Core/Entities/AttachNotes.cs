using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class AttachNotes : AuditableEntity
    {
        [StringLength(250)]
        public string? Notes { get; set; }
    }
}
