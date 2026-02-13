using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class TenantBasicDetail : AuditableEntity
    {
        public string CompanyName { get; set; }
        public string? ShortLable { get; set; }
        public string? UniqueIdentifier { get; set; }
        public string Designation { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Zip { get; set; }
        public string PrimaryContact { get; set; }
        public string? Mobile { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string? MedicalServiceId { get; set; }
        public string? SubscriptionTier { get; set; }
        public string? ChargePerUser { get; set; }
        public string? permittedUsers { get; set; }
        public Guid TenantId { get; set; }
        public virtual Tenant Tenant { get; set; }
        public virtual ICollection<Facility> Facility { get; set; }

    }
}
