using Naava.Application.DTO.Auditable;
using System.ComponentModel;

namespace Naava.Application.DTO.CompletedPreOp
{
    public record CompletedPreOpRequest : AuditableRequest
    {
        public int PreopId { get; set; }
        [DefaultValue(false)]
        public bool IsCompleted { get; set; }
    }
}
