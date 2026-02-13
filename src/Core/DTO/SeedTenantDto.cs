namespace Naava.Core.DTO
{
    public class SeedTenantDto
    {
        public string TenantName { get; set; }

        public string DataKey { get; set; }

        public bool HasOwnDb { get; set; }
        public string DbInfoName { get; set; }

        public SeedTenantDto(string tenantName, string dataKey, bool hasOwnDb, string dbInfoName)
        {
            TenantName = tenantName;
            DataKey = dataKey;
            HasOwnDb = hasOwnDb;
            DbInfoName = dbInfoName;
        }
    }
}
