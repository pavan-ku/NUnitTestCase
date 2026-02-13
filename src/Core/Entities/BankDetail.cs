using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class BankDetail : AuditableEntity
    {
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string RoutingNo { get; set; }
        public string PercentageOfPay { get; set; }
        public string AccountType { get; set; }
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<EmployeeDetail> EmployeeDetails { get; set; }
    }
}
