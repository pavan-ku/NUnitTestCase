using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.HiringInitiatives
{
    public record HiringInitiativesRequest : AuditableRequest
    {
        public string description { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public string status { get; set; }
        public string templateDetails { get; set; }
        public int JobId { get; set; }

    }

}
