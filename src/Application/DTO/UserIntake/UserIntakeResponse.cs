using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.UserIntake
{
    public record UserIntakeResponse : AuditableResponse
    {
        public Guid userId { get; set; }
        public string? yourQuery { get; set; }
        public ChannelTypeEnum? Module { get; set; }
        public SubModuleEnum? subModule { get; set; }
        public string? employerName { get; set; }
        public string? referredBy { get; set; }
        public string? referrerEmail { get; set; }
        public DateTime? referredDate { get; set; }
        public DateTime? lastRegistration { get; set; }
        public List<SelectServices>? selectService { get; set; }
        public UserInformationResponse User { get; set; }
    }
}
