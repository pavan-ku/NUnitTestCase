namespace Naava.Application.DTO.Admin
{
    public record PermissionInfoWithSelectDto
    {
        public string GroupName { get; set; }
        public string Description { get; set; }
        public string PermissionName { get; set; }
        public bool Selected { get; set; }
    }
}
