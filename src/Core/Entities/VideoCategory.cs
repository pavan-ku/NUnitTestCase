using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class VideoCategory : AuditableEntity
    {
        public string Name { get; set; }
        public virtual ICollection<Video> Videos { get; set; }
    }
}
