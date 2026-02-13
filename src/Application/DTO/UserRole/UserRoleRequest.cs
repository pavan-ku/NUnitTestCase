using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserRole
{
    public record UserRoleRequest : AuditableRequest
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
