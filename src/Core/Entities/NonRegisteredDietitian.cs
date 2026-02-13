
using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class NonRegisteredDietitian : AuditableEntity
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Type { get; set; }
        public string EmailId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
