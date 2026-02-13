using Naava.Application.DTO.Auditable;

namespace Naava.Application.DTO.PerformanceReview
{
    public record PerformanceReviewRequest : AuditableRequest
    {
        public List<ReviewClass> review { get; set; }
        public string overAllNotes { get; set; }
        public int performanceGrade { get; set; }
        public string EmployeeId { get; set; }
        public int GoalsForRoleId { get; set; }
    }
    public record ReviewClass
    {
        public string Incentive { get; set; }
        public string Comment { get; set; }
    }
}
