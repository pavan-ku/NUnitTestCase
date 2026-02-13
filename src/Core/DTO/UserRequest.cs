namespace Naava.Core.DTO
{
    public class UserRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public List<string>? RoleNames { get; set; }
        public string? TenantName { get; set; }
    }
}
