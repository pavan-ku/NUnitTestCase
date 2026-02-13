using Naava.Core.Entities.BaseEntity;
namespace Naava.Core.Entities
{
    public class IssueProducts : AuditableEntity
    {
        public string SupplementaryProducts { get; set; }
        public DateTime IssueDate { get; set; }
        public Guid UserId { get; set; }
    }
}
