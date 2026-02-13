using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.BankDetails;
using Naava.Application.DTO.User;

namespace Naava.Application.DTO.EmployeeDetail
{
    public record EmployeeDetailResponse : AuditableResponse
    {
        public string? SSN { get; set; }
        public string? EmployeeId { get; set; }
        public DateTime? DateOfHire { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Fedaral { get; set; }
        public string? Shift { get; set; }
        public string? WorkLocation { get; set; }
        public int? NoOfDependentsUnder17 { get; set; }
        public int? NoOfOtherDependents { get; set; }
        public double? HourlyNonExempt { get; set; }
        public double? HourlyExempt { get; set; }
        public double? SalaryNonExempt { get; set; }
        public double? SalaryExempt { get; set; }
        public string? Status { get; set; }
        public bool? CheckBox { get; set; }
        public string? Comments { get; set; }
        public Guid? UserId { get; set; }
        public UserResponse? User { get; set; }
        public int? BankDetailId { get; set; }
        public BankDetailsResponse? BankDetail { get; set; }
    }
}
