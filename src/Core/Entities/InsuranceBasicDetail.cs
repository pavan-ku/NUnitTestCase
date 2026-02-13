using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;

namespace Naava.Core.Entities
{
    public class InsuranceBasicDetail : AuditableEntity
    {
        public string? SubscriberFirstName { get; set; }
        public string? SubscriberLastName { get; set; }
        public DateTime? DOB { get; set; }
        public string? RelationWithProspect { get; set; }
        public string? Employer { get; set; }
        public string? IDNumber { get; set; }
        public string? InsuranceName { get; set; }
        public string? GroupNumber { get; set; }
        public string CustomerServicePhoneNumber { get; set; }
        public string AttachmentsUrl { get; set; }
        public InsuranceType InsuranceType { get; set; }
        public Guid UserId { get; set; }
        public virtual VOB VOB { get; set; }
        public virtual ICollection<InsurancePlanEfficiency>? InsurancePlanEfficiency { get; set; }


    }
}
