using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PatientLeadNurturing
{
    public record PatientLeadNurturingRequest : AuditableRequest
    {
        public string LeadNurturinglist { get; set; }
        public List<Status> Hot { get; set; }
        public List<Status> Warm { get; set; }
        public List<Status> Cold { get; set; }
    }
    public record Status
    {
        public int Type { get; set; }
        public bool IsActive { get; set; }
        public string value { get; set; }
    }

}
