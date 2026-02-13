namespace Naava.Core.Entities
{
    public class Chat : EntityBase
    {
        public Guid User1 { get; set; }
        public Guid User2 { get; set; }
        public virtual ICollection<Message>? Messages { get; set; }
    }
}
