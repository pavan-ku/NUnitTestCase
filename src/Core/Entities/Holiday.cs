using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class Holiday : AuditableEntity
    {
        public int Year { get; set; }
        public DateTime CalenderDate { get; set; }
        public string? Description { get; set; }
    }
}
