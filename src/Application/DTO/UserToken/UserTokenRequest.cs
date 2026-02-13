using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserToken
{
    public record UserTokenRequest : AuditableRequest
    {

        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
