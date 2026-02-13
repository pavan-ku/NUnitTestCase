using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserClaim
{
    public record UserClaimResponse : AuditableResponse
    {

        // public Guid Id { get; set; }
        public string UserId { get; set; }
        public string ClaimType { get; set; }

        public string ClaimValue { get; set; }
    }
}
