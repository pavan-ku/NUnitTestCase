using Naava.Core.Entities.BaseEntity;


namespace Naava.Core.Entities
{
    public class FeedBack : AuditableEntity
    {
        public double Rating { get; set; }
        public string Comments { get; set; }
        public Guid UserID { get; set; }
    }
}
