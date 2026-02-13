using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.GoalForRole
{
    public record GoalsForRoleRequest : AuditableRequest
    {
        public string GoalDescription { get; set; }
        public DateTime EffectiveStartDate { get; set; }
        public DateTime EffectiveEndDate { get; set; }
        public Guid RoleId { get; set; }


    }
}
