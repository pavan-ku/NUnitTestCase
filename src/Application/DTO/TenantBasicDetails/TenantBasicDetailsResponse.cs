using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantBasicDetails
{
    public record TenantBasicDetailsResponse : AuditableResponse
    {
        public string companyName { get; set; }
        public string? shortLable { get; set; }
        public string? uniqueIdentifier { get; set; }
        public string designation { get; set; }
        public string firstName { get; set; }
        public string? middleName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string? street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string zip { get; set; }
        public string primaryContact { get; set; }
        public string? mobile { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public Guid tenantId { get; set; }
        public List<MedicalServiceId>? MedicalServiceId { get; set; }
        public List<PermitedUser>? permittedUsers { get; set; }
        public string? SubscriptionTier { get; set; }
        public string? ChargePerUser { get; set; }
    }
}
