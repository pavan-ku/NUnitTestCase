using System.ComponentModel;

namespace Naava.Application.DTO.User
{
    public record UpdateUserRequest : UserEmployeeRequest
    {
        [DefaultValue(typeof(Guid), "00000000-0000-0000-0000-000000000000")]
        public Guid Id { get; set; } = Guid.Empty;
    }
}
