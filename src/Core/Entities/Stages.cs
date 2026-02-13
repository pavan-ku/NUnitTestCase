using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Stages : AuditableEntity
    {
        public string StageTitle { get; set; }
        public string? Description { get; set; }
        public string? StageCode { get; set; }
    }
}
