using Naava.Application.DTO.Auditable;
using System.ComponentModel.DataAnnotations;

namespace Naava.Application.DTO.Panel
{
    public record PanelRequest : AuditableRequest
    {
        [StringLength(450)]
        public string employeeId { get; set; }
        [StringLength(50)]
        public string roleName { get; set; }

    }
}
