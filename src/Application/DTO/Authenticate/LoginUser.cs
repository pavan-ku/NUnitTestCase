using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.Login
{
    public record LoginUser : IAuditableRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
