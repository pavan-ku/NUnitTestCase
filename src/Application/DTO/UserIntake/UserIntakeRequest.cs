using Naava.Application.DTO.Address;
using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;
using Naava.Core.Enums;

namespace Naava.Application.DTO.UserIntake
{
    public record UserIntakeRequest : AuditableRequest
    {
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Mobile { get; set; }
        public string? HomePhone { get; set; }
        public string CountryCodeMobile { get; set; } = "+1";
        public string? CountryCodePhoneNumber { get; set; }
        public int? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? yourQuery { get; set; }
        public SubModuleEnum? subModule { get; set; }
        public Guid UserId { get; set; }
        public string? employerName { get; set; }
        public string? referredBy { get; set; }
        public string? referrerEmail { get; set; }
        public DateTime referredDate { get; set; }
        public DateTime? lastRegistration { get; set; }
        public ChannelTypeEnum intake { get; set; }//or Module
        public List<SelectServices>? selectService { get; set; }
        public Guid? TenantId { get; set; }
        public string? Title { get; set; }
        public ICollection<Questionnaire>? questionnaire { get; set; }
        public virtual ICollection<AddressRequest>? Addresses { get; set; }
    }
    public record SelectServices
    {
        public string Name { get; set; }
        public bool Iselected { get; set; }
    }
}
