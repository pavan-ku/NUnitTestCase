using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.FeedBack
{
    public record FeedBackRequest : AuditableRequest
    {
        public double Rating { get; set; }
        public string Comments { get; set; }
        public Guid UserID { get; set; }
    }
}
