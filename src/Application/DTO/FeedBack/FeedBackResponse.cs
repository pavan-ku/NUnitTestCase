using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.FeedBack
{
    public record FeedBackResponse : AuditableResponse
    {
        public double Rating { get; set; }
        public string Comments { get; set; }
        public Guid UserID { get; set; }
        public UserResponse User { get; set; }
    }
}
