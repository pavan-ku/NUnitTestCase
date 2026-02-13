using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PreAuthorization : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string AuthorizationNumber { get; set; }
        public DateTime ValidThroughDate { get; set; }
        public string Document { get; set; }
    }
}
