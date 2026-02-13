using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.ReferenceChecks
{
    public record ReferenceChecksResponse : AuditableResponse
    {
        public int jobId { get; set; }
        public string firstName { get; set; }
        public string? middleName { get; set; }
        public string lastName { get; set; }
        public DateTime date { get; set; }
        public string refereeFirstName { get; set; }
        public string refereeMiddleName { get; set; }
        public string refereeLastName { get; set; }
        public string titles { get; set; }
        public string company { get; set; }
        public string mobileNumber { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public string jobTitle { get; set; }
        public string performance { get; set; }
        public string reasonForLeaving { get; set; }
        public bool eligibleForRehire { get; set; }
        public string strengthAndImprovements { get; set; }
        public string workingWithTeams { get; set; }
        public string customerService { get; set; }
        public string generalAttitude { get; set; }
        public string careerHilights { get; set; }
        public string overallPerformance { get; set; }
        public string recommendation { get; set; }
        public bool finalDecision { get; set; }
    }
}
