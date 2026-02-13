using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.Role
{
    public record RoleResponse : AuditableResponse
    {
        public Guid id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ShortLabel { get; set; }
        public RoleTypeEnum RoleType { get; set; }

    }
}
