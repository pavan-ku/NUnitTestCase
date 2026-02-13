using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.GoalForRole
{
    public record GoalsForRoleResponse : AuditableResponse
    {
        public string goalDescription { get; set; }
        public DateTime effectiveStartDate { get; set; }
        public DateTime effectiveEndDate { get; set; }
        public Guid RoleId { get; set; }


    }
}
