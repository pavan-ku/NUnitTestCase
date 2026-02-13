using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class BackgroundCheck : AuditableEntity
    {
        public int JobId { get; set; }
        public virtual Job Job { get; set; }
        public string FirstName { get; set; }
        public string? MiddeleName { get; set; }
        public string LastName { get; set; }
        public DateTime Date { get; set; }
        public string Document { get; set; }
    }
}
