using Naava.Application.DTO.Address;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.DTO.User
{
    public record UserRequest
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? NormalizedUserName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public DateTime? DOB { get; set; }
        public Gender Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? PhoneNumber { get; set; }
        public string Mobile { get; set; } = "9999999999";
        public string CountryCodeMobile { get; set; } = "+1";
        public string? CountryCodePhoneNumber { get; set; }

        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public bool? IsActive { get; set; }
        public string[]? Roles { get; set; }
        public Guid? TenantId { get; set; }
        public string? DisplayName { get; set; }
        public string? Title { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ChannelTypeEnum? Intake { get; set; }
        public List<Questionnaire>? Questionnaire { get; set; }
        public virtual ICollection<AddressRequest>? Addresses { get; set; }
    }
}

