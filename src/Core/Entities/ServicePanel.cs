using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class ServicePanel : AuditableEntity
    {
        [StringLength(450)]
        public string employeeId { get; set; }
        [StringLength(450)]
        public string prospectId { get; set; }
        [StringLength(50)]
        public string roleName { get; set; }
    }
}
