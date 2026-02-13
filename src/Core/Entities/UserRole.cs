using Microsoft.AspNetCore.Identity;
using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Naava.Core.Entities
{
    public class UserRole : IdentityUserRole<Guid>, IAuditableEntity
    {
        #region
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        #endregion
        public virtual User? User { get; set; }
        public virtual Role? Role { get; set; }
    }
}
