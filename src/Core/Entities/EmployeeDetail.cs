using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class EmployeeDetail : AuditableEntity
    {
        public string? SSN { get; set; }
        public string? EmployeeID { get; set; }
        public DateTime? DateOfHire { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Fedaral { get; set; }
        public string? WorkLocation { get; set; }
        public int? NoOfDependentsUnder17 { get; set; }
        public int? NoOfOtherDependents { get; set; }
        public double? HourlyNonExempt { get; set; }
        public double? HourlyExempt { get; set; }
        public double? SalaryNonExempt { get; set; }
        public double? SalaryExempt { get; set; }
        public string? Shift { get; set; }
        public string? Status { get; set; }
        public bool? CheckBox { get; set; }
        public string? Comments { get; set; }
        public Guid UserId { get; set; }
        public virtual User? User { get; set; }
        public int? BankDetailId { get; set; }
        public virtual BankDetail? BankDetail { get; set; }
    }
}
