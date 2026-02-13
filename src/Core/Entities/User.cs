using Microsoft.AspNetCore.Identity;
using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class User : IdentityUser<Guid>, IAuditableEntity
    {
        [StringLength(50)]
        public string? FirstName { get; set; }
        [StringLength(50)]
        public string? MiddleName { get; set; }
        [StringLength(50)]
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public Gender Gender { get; set; }
        public string? MaritalStatus { get; set; }
        [StringLength(10)]
        public string? HomePhone { get; set; }
        [StringLength(10)]
        public string Mobile { get; set; } = "9999999999";
        public string? Status { get; set; }
        [StringLength(50)]
        public string? DisplayName { get; set; }
        [StringLength(10)]
        public string? Title { get; set; }
        public string? ProfileImage { get; set; }
        [StringLength(10)]
        public string CountryCodeMobile { get; set; } = "+1";
        [StringLength(10)]
        public string? CountryCodeHomePhone { get; set; } = "+1";
        public virtual ICollection<UserTenant>? UserTenants { get; set; }
        public virtual ICollection<UserAddress>? UserAddresses { get; set; }
        public virtual ICollection<UserClaim>? Claims { get; set; }
        public virtual ICollection<UserLogin>? Logins { get; set; }
        public virtual ICollection<UserToken>? Tokens { get; set; }
        public virtual ICollection<UserRole>? UserRoles { get; set; }
        public virtual ICollection<CommunicationDetail>? CommunicationDetails { get; set; }
        public virtual ICollection<EmployeeDetail>? EmployeeDetails { get; set; }
        public virtual ICollection<BankDetail>? BankDetails { get; set; }
        public virtual ICollection<PreviousPassword>? PreviousPasswords { get; set; }
        public virtual UserOTP? UserOTP { get; set; }
        public virtual UserThemePreference? ApplicationUserPreferance { get; set; }

        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid DeletedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime DeletedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public bool IsChangePassword { get; set; }
    }
}
