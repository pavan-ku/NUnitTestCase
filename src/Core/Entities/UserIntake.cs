using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;

namespace Naava.Core.Entities
{
    public class UserIntake : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string? YourQuery { get; set; }
        public ChannelTypeEnum? Module { get; set; }
        public SubModuleEnum? SubModule { get; set; }
        public string? EmployerName { get; set; }
        public string? ReferredBy { get; set; }
        public string? ReferrerEmail { get; set; }
        public DateTime? ReferredDate { get; set; }
        public DateTime? LastRegistration { get; set; }
        public string? SelectService { get; set; }
    }
}
