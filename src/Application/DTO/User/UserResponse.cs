using Naava.Application.DTO.CommunicationDetail;
using Naava.Application.DTO.IntakeAndFinance;
using Naava.Application.DTO.UserAddress;
using Naava.Application.DTO.UserRole;
using Naava.Application.DTO.UserTenant;
using Naava.Core.Enums;

namespace Naava.Application.DTO.User
{
    public record UserResponse
    {

        public Guid id { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? NormalizedUserName { get; set; }
        public string? Email { get; set; }
        public string Password { get; set; }
        public DateTime? DOB { get; set; }
        public Gender Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Status { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Mobile { get; set; }
        public string CountryCodeMobile { get; set; } = "+1";
        public string? CountryCodePhoneNumber { get; set; }

        public DateTime? CreatedDate { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public Guid? TenantId { get; set; }
        public int? AddressId { get; set; }
        public string? DisplayName { get; set; }
        public string? Title { get; set; }


        public ChannelTypeEnum? Intake { get; set; }
        public virtual ICollection<UserAddressResponse>? UserAddresses { get; set; }
        public ICollection<CommunicationDetailResponse>? CommunicationDetails { get; set; }
        public IntakeAndFinanceResponse? IntakeAndFinance { get; set; }
        public virtual ICollection<UserRoleResponse>? UserRoles { get; set; }
        public virtual ICollection<UserTenantResponse>? UserTenants { get; set; }
    }


}
