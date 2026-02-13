using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserToken
{
    public record UserTokenResponse : AuditableResponse
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}
