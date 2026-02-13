using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ProfessionalAssociates : AuditableEntity
    {
        public string PracticeName { get; set; }
        public string ShortLable { get; set; }
        public string OfficePhone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string NpiNo { get; set; }
        public int BusinessAddressId { get; set; }
        public BusinessAddress BusinessAddress { get; set; }
        public string PractitionerName { get; set; }
        public string PractitionerEmail { get; set; }
        public string Designation { get; set; }
        public string PractitionerNpiNo { get; set; }
        public string Speciality { get; set; }
        public string SkillDescription { get; set; }
        public string Services { get; set; }
        public int PracticeId { get; set; }
    }
}
