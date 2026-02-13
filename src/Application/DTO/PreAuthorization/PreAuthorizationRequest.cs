using Naava.Application.DTO.Auditable;
using Naava.Core.Entities;

namespace Naava.Application.DTO.PreAuthorization
{
    public record PreAuthorizationRequest : AuditableRequest
    {
        public Guid userId { get; set; }
        public string authorizationNumber { get; set; }
        public DateTime validThroughDate { get; set; }
        public FileRequestDto? document { get; set; }
    }

}
