using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.UserLogin
{
    public record UserLoginRequest : AuditableRequest
    {

        public string ProviderDisplayName { get; set; }
        public string Password { get; set; }

    }
}
