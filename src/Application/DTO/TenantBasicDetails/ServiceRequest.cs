using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.TenantBasicDetails
{
    public record ServiceRequest : AuditableRequest
    {
        public List<MedicalServiceId> MedicalServiceId { get; set; }
        public string? SubscriptionTier { get; set; }
        public string? ChargePerUser { get; set; }
        public List<PermitedUser>? permittedUsers { get; set; }
    }

    public record MedicalServiceId
    {
        public string ServiceName { get; set; }
    }
}
