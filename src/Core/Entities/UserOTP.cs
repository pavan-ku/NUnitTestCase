using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public record UserOTP : IAuditableEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int OTP { get; set; }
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
