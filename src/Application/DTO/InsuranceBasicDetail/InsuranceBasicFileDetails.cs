using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.InsuranceBasicDetail
{
    public record InsuranceBasicFileDetailsResponse : AuditableResponse
    {
        public string? SubscriberFirstName { get; set; }
        public string? SubscriberLastName { get; set; }
        public DateTime? DOB { get; set; }
        public string? RelationWithProspect { get; set; }
        public string? Employer { get; set; }
        public string? IDNumber { get; set; }
        public string? InsuranceName { get; set; }
        public string? GroupNumber { get; set; }
        public Guid? UserId { get; set; }
        public string? CustomerServicePhoneNumber { get; set; }
        public List<InsuranceFile>? AttachmentsUrl { get; set; }
        public InsuranceType? InsuranceType { get; set; }
    }
    public record InsuranceFile
    {
        public string Name { get; set; }
    }
}
