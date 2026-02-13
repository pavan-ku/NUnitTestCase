using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.UserRole
{
    public record UserRoleResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Role { get; set; }
        public UserResponse User { get; set; }
    }
}
