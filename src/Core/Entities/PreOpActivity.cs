using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PreOpActivity : AuditableEntity
    {
        public string? ShortName { get; set; }
        public string LongName { get; set; }
    }
}
