using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class Panel : AuditableEntity
    {
        [StringLength(450)]
        public string employeeId { get; set; }
        [StringLength(50)]
        public string roleName { get; set; }

    }
}
