using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.AssignRoles
{
    public record AssignRoleRequest : IAuditableRequest
    {
        public string? EmployeeID { get; set; }
        public string[] RoleId { get; set; }
        public DateTime? StartDate { get; set; }
    }
}
