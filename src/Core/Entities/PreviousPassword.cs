using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class PreviousPassword : IAuditableEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        [StringLength(3000)]
        public virtual string? PasswordHash { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public virtual User? User { get; set; }
    }
}
