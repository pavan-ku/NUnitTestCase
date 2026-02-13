using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class AssignTask : AuditableEntity
    {
        public Guid AssignTo { get; set; }
        [StringLength(50)]
        public string Priority { get; set; }
        public DateTime DueDate { get; set; }
        [StringLength(50)]
        public string TaskName { get; set; }
        public string? TaskDescription { get; set; }
        public UserType UserType { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }
        public string? UploadDocument { get; set; }
    }

    public enum UserType
    {
        Employee,
        Patient
    }
}
