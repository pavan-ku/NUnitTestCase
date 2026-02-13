namespace Naava.Application.DTO.Role
{
    public record UpdateRoleRequest : RoleRequest
    {

        //[DefaultValue(typeof(Guid), "00000000-0000-0000-0000-000000000000")]
        //public Guid Id { get; set; } = Guid.Empty;
        public Guid id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }


    }
}
