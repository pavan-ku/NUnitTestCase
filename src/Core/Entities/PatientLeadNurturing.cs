using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class PatientLeadNurturing : AuditableEntity
    {
        public string LeadNurturinglist { get; set; }
        public string Hot { get; set; }
        public string Warm { get; set; }
        public string Cold { get; set; }
    }
}
