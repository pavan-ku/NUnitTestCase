using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Modules : AuditableEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
