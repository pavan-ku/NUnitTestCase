using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TaskForRole
{
    public record TaskForRoleResponse : AuditableResponse
    {
        public int TaskId { get; set; }
        public Guid RoleId { get; set; }
    }
}
