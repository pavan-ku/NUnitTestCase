using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class AcknowledgeDocuments : AuditableEntity
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public string SpecificDocuments { get; set; }
        public bool? IsChecked { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
