using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class Video : AuditableEntity
    {
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(3000)]
        public string VideoFiles { get; set; }
        public int? CategoryId { get; set; }
        public virtual VideoCategory? VideoCategory { get; set; }
        public int SequenceNumber { get; set; }
        public string Feature { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
