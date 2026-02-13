using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.NonRegisteredDietitian
{
    public record NonRegisteredDietitianResponse : AuditableResponse
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Type { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
