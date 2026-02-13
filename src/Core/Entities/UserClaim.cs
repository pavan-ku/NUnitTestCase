using Microsoft.AspNetCore.Identity;
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class UserClaim : IdentityUserClaim<Guid>, IAuditableEntity
    {
        #region 
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        #endregion
        public virtual User? User { get; set; }
    }
}
