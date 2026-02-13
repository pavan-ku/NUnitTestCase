using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SignDocuments : AuditableEntity
    {
        public string Signature { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
        public string IpAddress { get; set; }
    }
}
