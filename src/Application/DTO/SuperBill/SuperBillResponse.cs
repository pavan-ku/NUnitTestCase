using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.ReceivePayment;
using Naava.Application.DTO.UserInfoForChat;

namespace Naava.Application.DTO.SuperBill
{
    public record SuperBillResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public virtual ICollection<ReceivedPaymentSuperbillResponse>? ReceivePayments { get; set; }
        public UserInfoForChatResponse? User { get; set; }
        public double TotalAmount { get; set; }
        public double? TotalPaidAmount { get; set; }

    }
}
