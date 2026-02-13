using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TaskForRole
{
    public record TaskForRoleRequest : AuditableRequest
    {
        public int TaskId { get; set; }
        public Guid RoleId { get; set; }
    }
}
