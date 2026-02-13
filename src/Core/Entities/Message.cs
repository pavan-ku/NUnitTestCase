namespace Naava.Core.Entities
{
    public class Message : EntityBase
    {
        public Guid SenderId { get; set; }
        public string MessageContent { get; set; }
        public MessageType MessageType { get; set; }
        public bool IsRead { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        //public Guid ChatId { get; set; }
        public virtual Chat Chat { get; set; }
    }

    public enum MessageType
    {
        Text = 1,
        File
    }
}
