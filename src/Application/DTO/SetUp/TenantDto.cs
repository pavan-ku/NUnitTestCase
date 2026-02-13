namespace Naava.Application.DTO.SetUp
{
    public record TenantDto
    {
        public TenantDto(string TenantName)
        {
        }
        public string TenantName { get; }
        public string Database { get; }
        public string ConnectionString { get; set; }
    }
}
