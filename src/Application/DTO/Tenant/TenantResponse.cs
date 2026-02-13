namespace Naava.Application.DTO.Tenant
{
    public record TenantResponse
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
        public string Database { get; set; }
        public string ConnectionString { get; set; }
        public bool IsActive { get; set; }

        // public static List<Tenant> TurnIntoDisplayFormat(Data)
    }
}
