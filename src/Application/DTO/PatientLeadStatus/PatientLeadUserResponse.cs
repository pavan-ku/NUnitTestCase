using Naava.Application.DTO.Auditable;
using Naava.Core.Enums;

namespace Naava.Application.DTO.PatientLeadStatus
{
    public record PatientLeadUserResponse : AuditableResponse
    {
        public Guid id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public DateTime? DOB { get; set; }
        public Gender Gender
        {
            get; set;

        }
    }
}
