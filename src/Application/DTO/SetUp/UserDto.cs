

namespace Naava.Application.DTO.SetUp
{
    public record UserDto
    {
        public UserDto(string email, string firstName, string role, Guid? tenantId)
        {
            Email = email;
            FirstName = firstName;
            Role = new string[] { role };
            TenantId = tenantId;
        }

        public string Email { get; set; }
        public string FirstName { get; set; }
        public string[]? Role { get; set; }
        public Guid? TenantId { get; set; }
    }
}
