using Naava.Core.Entities.BaseEntity;
using Naava.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    /// <summary>
    /// 
    /// </summary>
    public class Payment : AuditableEntity
    {
        public Guid UserId { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public PaymentModeEnum? PaymentMode { get; set; }
        public PaymentType? PaymentType { get; set; }
        public double Amount { get; set; }
        [StringLength(3000)]
        public string? PaymentDetailInfo { get; set; }
        public bool IsPartial { get; set; }
        [StringLength(100)]
        public string? TransactionId { get; set; }
        public virtual ICollection<RPPayment>? RPPayments { get; set; }
    }
}
