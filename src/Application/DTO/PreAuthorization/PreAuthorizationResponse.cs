using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreAuthorization
{
    public record PreAuthorizationResponse : AuditableResponse
    {
        public Guid userId { get; set; }
        public string authorizationNumber { get; set; }
        public DateTime validThroughDate { get; set; }
        public string document { get; set; }
    }
}
