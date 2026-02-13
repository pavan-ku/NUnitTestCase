using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ControlParameter : AuditableEntity
    {
        public string Parameter { get; set; }
        public string Value { get; set; }

    }
}
