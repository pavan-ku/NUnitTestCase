using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.RoleClaim
{
    public record RoleClaimRequest : AuditableRequest
    {
        public string RoleId { get; set; }

        public string ClaimType { get; set; }

        public string ClaimValue { get; set; }

    }
}
