using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.UserInfoForChat;

namespace Naava.Application.DTO.SuperBill
{
    public record SuperBillReceivePaymentResponse : AuditableResponse
    {
        public Guid UserId { get; set; }
        public UserInfoForChatResponse? User { get; set; }
        public double TotalAmount { get; set; }
        public double? TotalPaidAmount { get; set; }

    }
}
