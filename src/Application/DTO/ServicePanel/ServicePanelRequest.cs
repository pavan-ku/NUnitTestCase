using Naava.Application.DTO.Auditable;
using System.ComponentModel.DataAnnotations;

namespace Naava.Application.DTO.ServicePanel
{
    public record ServicePanelRequest : AuditableRequest
    {
        //[StringLength(450)]
        //public string employeeId { get; set; }
        [StringLength(450)]
        public string prospectId { get; set; }
        [StringLength(50)]
        public string roleName { get; set; }
    }
}
