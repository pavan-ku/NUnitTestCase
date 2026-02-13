using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.InterviewDetails
{
    public record InterviewDetailsResponse : AuditableResponse
    {
        public int hiringInitiativeId { get; set; }
        public int jobId { get; set; }
        public string jobClass { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public double experience { get; set; }
        public DateTime date { get; set; }
        public TimeOnly time { get; set; }
        public string interviewer { get; set; }
        public string status { get; set; }
        public string selectionStatus { get; set; }
        public string notes { get; set; }
    }
}
