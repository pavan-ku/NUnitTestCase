using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RoleClaim
{
    public record RoleClaimResponse : AuditableResponse
    {
        public int RoleId { get; set; }
        public string ClaimType { get; set; }

        public string ClaimValue { get; set; }
    }
}
