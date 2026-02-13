using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PreAuthorization
{
    public record PreAuthorizationFileResponse : AuditableResponse
    {
        public string authorizationNumber { get; set; }
        public DateTime validThroughDate { get; set; }
    }
}
