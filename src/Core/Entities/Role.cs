using Microsoft.AspNetCore.Identity;
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Role : IdentityRole<Guid>, IAuditableEntity
    {
        #region 
        public string Code { get; set; }
        public string? Description { get; set; }
        public string? ShortLabel { get; set; }

        public RoleTypeEnum RoleType { get; set; }

        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        #endregion
        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<RoleClaim>? RoleClaims { get; set; }
    }
}
