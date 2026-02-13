using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class ReferenceCheck : AuditableEntity
    {
        public int JobId { get; set; }
        public virtual Job Job { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime Date { get; set; }
        public string RefereeFirstName { get; set; }
        public string RefereeMiddleName { get; set; }
        public string RefereeLastName { get; set; }
        public string Titles { get; set; }
        public String company { get; set; }
        public string MobileNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string JobTitle { get; set; }
        public string Performance { get; set; }
        public string ReasonForLeaving { get; set; }
        public bool EligibleForRehire { get; set; }
        public string StrengthAndImprovements { get; set; }
        public string WorkingWithTeams { get; set; }
        public string CustomerService { get; set; }
        public string GeneralAttitude { get; set; }
        public string CareerHilights { get; set; }
        public string OverallPerformance { get; set; }
        public string Recommendation { get; set; }
        public bool FinalDecision { get; set; }
    }
}
