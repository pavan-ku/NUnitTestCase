namespace Naava.Application.DTO.Tenant
{
    public record TenantRequest
    {
        public TenantRequest(string tenantName, string database, string connectionString)
        {
            TenantName = tenantName;
            Database = database;
            ConnectionString = connectionString;
        }
        public Guid? TenantId { get; set; }
        public string TenantName { get; set; }
        public string Database { get; set; }
        public string ConnectionString { get; set; }
        public bool IsActive { get; set; }
    }
}
