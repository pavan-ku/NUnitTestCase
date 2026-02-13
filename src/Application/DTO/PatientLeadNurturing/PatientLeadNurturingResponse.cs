using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PatientLeadNurturing
{
    public record PatientLeadNurturingResponse : AuditableResponse
    {
        public string LeadNurturinglist { get; set; }
        public List<Status> Hot { get; set; }
        public List<Status> Warm { get; set; }
        public List<Status> Cold { get; set; }
    }
}
