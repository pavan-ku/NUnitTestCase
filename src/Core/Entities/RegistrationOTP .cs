using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public record RegistrationOTP : IAuditableEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int EmailOTP { get; set; }
        [StringLength(100)]
        public string? Email { get; set; }
        [StringLength(10)]
        public string? Mobile { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}
