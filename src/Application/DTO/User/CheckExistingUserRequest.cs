namespace Naava.Application.DTO.User
{
    public record CheckExistingUserRequest
    {
        public CheckExistingUserRequest(string email, Guid? tenantId)
        {
            Email = email;
            TenantId = tenantId;
        }
        public string? Email { get; set; }
        public Guid? TenantId { get; set; }
    }

    public record UserExist
    {
        public bool IsUserExist { get; set; }
        public bool IsUserTenantExist { get; set; }
        public Guid? UserId { get; set; }
    }
}
